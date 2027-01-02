using Cuentia.Shared.DTOs.Currency;

namespace Cuentia.Application.Interfaces;

public interface ICurrencyService : ICuentiaService<CurrencyReadDto, CurrencyCreateDto>
{
    Task<CurrencyReadWithRelationsDto> GetOneWithRelations(int ID);
}
