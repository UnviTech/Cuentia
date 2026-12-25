using Cuentia.Application.DTOs.Currency;

namespace Cuentia.Application.Interfaces;

public interface ICurrencyService
{
    Task<IEnumerable<CurrencyReadDto>> GetAll();
    Task<CurrencyReadDto> GetOne(int ID);
    Task<CurrencyReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<CurrencyReadDto> Create(CurrencyCreateDto dto);
    Task Delete(int ID);
}
