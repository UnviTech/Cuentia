using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.PaymentMethod;

namespace Cuentia.Application.MappingProfiles;

public class PaymentMethodProfile : CuentiaProfile<PaymentMethod, PaymentMethodReadDto, PaymentMethodReadWithRelationsDto, PaymentMethodCreateDto>
{
    public PaymentMethodProfile()
    {
        CreateMap<PaymentMethodUpdateDto, PaymentMethod>().ReverseMap();
    }
}
