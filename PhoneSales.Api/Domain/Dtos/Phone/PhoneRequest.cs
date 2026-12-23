namespace PhoneSales.Api.Domain.Dtos.Phone;

public class PhoneRequest
{
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int StorageGb { get; set; }
}
