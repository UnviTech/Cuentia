using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Account;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/accounts")]
/// <summary>
/// Controller: Accounts
/// - Endpoints CRUD para cuentas.
/// - Valida DTOs y delega operaciones a IAccountService.
/// - Mantiene el controlador delgado sin lógica de negocio.
/// </summary>
public class AccountsController : CuentiaController<IAccountService, AccountReadDto, AccountReadWithRelationsDto, AccountCreateDto>
{
    public AccountsController(IAccountService service) : base(service) { }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<AccountReadDto>> Update(int id, [FromBody] AccountUpdateDto dto) => Ok(await _service.Update(id, dto));
}
