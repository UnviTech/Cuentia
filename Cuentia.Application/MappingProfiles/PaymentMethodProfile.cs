using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.PaymentMethod;

namespace Cuentia.Application.MappingProfiles;

public class PaymentMethodProfile : Profile
{
    public PaymentMethodProfile()
    {
        CreateMap<PaymentMethod, PaymentMethodReadDto>().ReverseMap();
        CreateMap<PaymentMethod, PaymentMethodReadWithRelationsDto>().ReverseMap();
        CreateMap<PaymentMethodCreateDto, PaymentMethod>().ReverseMap();
        CreateMap<PaymentMethodUpdateDto, PaymentMethod>().ReverseMap();
    }
}
