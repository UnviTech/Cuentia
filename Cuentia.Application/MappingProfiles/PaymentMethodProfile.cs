using Cuentia.Application.DTOs.PaymentMethod;
using Cuentia.Domain.Models;

using AutoMapper;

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
