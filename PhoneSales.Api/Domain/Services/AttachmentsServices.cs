using Microsoft.EntityFrameworkCore;
using PhoneSales.Api.Core.Database;
using PhoneSales.Api.Domain.Dtos.Attachments;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Domain.Services;

public class AttachmentsServices : IAttachmentsServices
{
    private readonly PhoneSalesDbContext _db;

    public AttachmentsServices(PhoneSalesDbContext db)
    {
        _db = db;
    }

    public async Task<AttachmentResponse> CreateAttachmentAsync(AttachmentRequest request)
    {
        await _db.Attachments.AddAsync(new Core.Entities.Attachments
        {
            FileName = request.FileName,
            ContentType = request.ContentType,
            Data = request.Data,
            CreatedAt = DateTime.UtcNow,
            PhoneId = request.PhoneId
        });
        await _db.SaveChangesAsync();

        return new AttachmentResponse
        {
            FileName = request.FileName,
            ContentType = request.ContentType,
            Data = request.Data,
            CreatedAt = DateTime.UtcNow,
            PhoneId = request.PhoneId
        };
    }

    public async Task<bool> DeleteAttachmentAsync(int id)
    {
        var attachment = await _db.Attachments.FindAsync(id);
        if (attachment == null)
        {
            return false;
        }

        _db.Attachments.Remove(attachment);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<AttachmentResponse>> GetAllAttachmentsAsync()
    {
        return await _db.Attachments.Select(a => new AttachmentResponse
        {
            FileName = a.FileName,
            ContentType = a.ContentType,
            Data = a.Data,
            CreatedAt = a.CreatedAt,
            PhoneId = a.PhoneId
        }).ToListAsync();
    }

    public async Task<AttachmentResponse?> GetAttachmentByIdAsync(int id)
    {
        var attachment = await _db.Attachments.FindAsync(id);
        if (attachment == null)
        {
            return null;
        }

        return new AttachmentResponse
        {
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            Data = attachment.Data,
            CreatedAt = attachment.CreatedAt,
            PhoneId = attachment.PhoneId
        };
    }
}
