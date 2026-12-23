using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Ui.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AttachmentsController : ControllerBase
{

    private readonly IAttachmentsServices _attachmentsService;

    public AttachmentsController(IAttachmentsServices attachmentsService)
    {
        _attachmentsService = attachmentsService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateAttachment(IFormFile file, int phoneId)
    {
        var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);

        var request = new Domain.Dtos.Attachments.AttachmentRequest
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            Data = memoryStream.ToArray(),
            PhoneId = phoneId,
            CreatedAt = DateTime.Now
        };
        var response = await _attachmentsService.CreateAttachmentAsync(request);
        return Ok(response);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAttachments()
    {
        var attachments = await _attachmentsService.GetAllAttachmentsAsync();
        return Ok(attachments);
    }


    [HttpGet("all/{id}")]
    public async Task<IActionResult> GetAttachmentById(int id)
    {
        var attachment = await _attachmentsService.GetAttachmentByIdAsync(id);
        if (attachment == null)
        {
            return NotFound();
        }
        return File(attachment.Data, attachment.ContentType, attachment.FileName);
    }
}
