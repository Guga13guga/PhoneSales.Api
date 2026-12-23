using System.ComponentModel.DataAnnotations;

namespace PhoneSales.Api.Domain.Dtos.Attachments;

public class AttachmentRequest
{
    public string FileName { get; set; } = string.Empty;  
    public string ContentType { get; set; } = string.Empty;
    public byte[] Data { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int PhoneId { get; set; }

}
