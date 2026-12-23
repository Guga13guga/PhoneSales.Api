using PhoneSales.Api.Domain.Dtos.Attachments;

namespace PhoneSales.Api.Domain.Interfaces;

public interface IAttachmentsServices
{
    Task<AttachmentResponse> CreateAttachmentAsync(AttachmentRequest request);
    Task<AttachmentResponse?> GetAttachmentByIdAsync(int id);
    Task<IEnumerable<AttachmentResponse>> GetAllAttachmentsAsync();
    Task<bool> DeleteAttachmentAsync(int id);
}
