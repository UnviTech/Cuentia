using Cuentia.Shared.DTOs.Currency;

namespace Cuentia.Application.Interfaces;

public interface ICurrencyService : ICuentiaService<CurrencyReadDto, CurrencyReadWithRelationsDto, CurrencyCreateDto>;
