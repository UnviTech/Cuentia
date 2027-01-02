using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Currency;

namespace Cuentia.Application.MappingProfiles;

public class CurrencyProfile : CuentiaProfile<Currency, CurrencyReadDto, CurrencyReadWithRelationsDto, CurrencyCreateDto>
{
    public CurrencyProfile()
    {
        CreateMap<CurrencyUpdateDto, Currency>().ReverseMap();
    }
}
