using PhoneSales.Api.Core.Database;
using PhoneSales.Api.Domain.Dtos.Phone;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Domain.Services;

public class PhonesServices : IPhonesService
{
    private readonly PhoneSalesDbContext _db;

    public PhonesServices(PhoneSalesDbContext db)
    {
        _db = db;
    }

    public void AddFewPhones(List<PhoneRequest> phoneRequests)
    {
        foreach (var phoneRequest in phoneRequests)
        {
            var phoneModel = new Core.Entities.PhoneModel
            {
                Name = phoneRequest.Name,
                Brand = phoneRequest.Brand,
                Sku = phoneRequest.Sku,
                Description = phoneRequest.Description,
                Price = phoneRequest.Price,
                Stock = phoneRequest.Stock,
                StorageGb = phoneRequest.StorageGb,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _db.PhoneModels.Add(phoneModel);
        }
        _db.SaveChanges();
    }

    public void AddPhone(PhoneRequest phoneRequest)
    {
        var phoneModel = new Core.Entities.PhoneModel
        {
            Name = phoneRequest.Name,
            Brand = phoneRequest.Brand,
            Sku = phoneRequest.Sku,
            Description = phoneRequest.Description,
            Price = phoneRequest.Price,
            Stock = phoneRequest.Stock,
            StorageGb = phoneRequest.StorageGb,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _db.PhoneModels.Add(phoneModel);
        _db.SaveChanges();
    }

    public List<PhoneResponse> GetAllPhones()
    {
        return _db.PhoneModels.Select(p => new PhoneResponse
        {
            Id = p.Id,
            Name = p.Name,
            Brand = p.Brand,
            Sku = p.Sku,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            StorageGb = p.StorageGb,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        }).ToList();
    }
}
