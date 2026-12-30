using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Currency;

namespace Cuentia.Application.MappingProfiles;

public class CurrencyProfile : Profile
{
    public CurrencyProfile()
    {
        CreateMap<Currency, CurrencyReadDto>().ReverseMap();
        CreateMap<Currency, CurrencyReadWithRelationsDto>().ReverseMap();
        CreateMap<CurrencyCreateDto, Currency>().ReverseMap();
        CreateMap<CurrencyUpdateDto, Currency>().ReverseMap();
    }
}
