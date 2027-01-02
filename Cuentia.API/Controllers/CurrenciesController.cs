using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Currency;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/currencies")]
/// <summary>
/// Controller: Currencies
/// - Provee endpoints CRUD para monedas (Currency).
/// - Delegación a ICurrencyService para la lógica de aplicación.
/// </summary>
public class CurrenciesController : CatalogController<ICurrencyService, CurrencyReadDto, CurrencyReadWithRelationsDto, CurrencyCreateDto>
{
    public CurrenciesController(ICurrencyService service) : base(service) { }
}
