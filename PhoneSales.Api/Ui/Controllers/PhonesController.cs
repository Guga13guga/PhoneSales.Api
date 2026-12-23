using Microsoft.AspNetCore.Mvc;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Ui.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PhonesController : ControllerBase
{
    private readonly IPhonesService _phonesService;
    public PhonesController(IPhonesService phonesService)
    {
        _phonesService = phonesService;
    }

    [HttpPost("add-few")]
    public IActionResult AddFewPhones([FromBody] List<Domain.Dtos.Phone.PhoneRequest> phoneRequests)
    {
        _phonesService.AddFewPhones(phoneRequests);
        return Ok();
    }

    [HttpPost]
    public IActionResult AddPhone([FromBody] Domain.Dtos.Phone.PhoneRequest phoneRequest)
    {
        _phonesService.AddPhone(phoneRequest);
        return Ok();
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_phonesService.GetAllPhones());
    }
}
