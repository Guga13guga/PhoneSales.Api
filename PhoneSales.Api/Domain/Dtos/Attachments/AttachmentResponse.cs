namespace PhoneSales.Api.Domain.Dtos.Attachments;

public class AttachmentResponse
{
    public string FileName { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public byte[]? Data { get; set; }

    public DateTime CreatedAt { get; set; }

    public int PhoneId { get; set; }
}
