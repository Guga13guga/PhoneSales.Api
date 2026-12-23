using PhoneSales.Api.Domain.Dtos.Phone;

namespace PhoneSales.Api.Domain.Interfaces;

public interface IPhonesService
{
    void AddPhone(PhoneRequest phoneRequest);

    List<PhoneResponse> GetAllPhones();

    void AddFewPhones(List<PhoneRequest> phoneRequests);
}
