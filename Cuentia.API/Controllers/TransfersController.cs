using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Transfer;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/transfers")]
/// <summary>
/// Controller: Transfers
/// - Provee endpoints para operaciones sobre Transfer.
/// - Sigue las mismas convenciones que otros controladores: delega la lógica a ITransferService,
///   documenta cada endpoint y devuelve códigos HTTP apropiados.
/// - Nota: no se implementa endpoint Update por petición del equipo.
/// </summary>
public class TransfersController : CuentiaController<ITransferService, TransferReadDto, TransferReadWithRelationsDto, TransferCreateDto>
{
    public TransfersController(ITransferService service) : base(service) { }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<TransferReadDto>> Update(int id, [FromBody] TransferUpdateDto dto) => Ok(await _service.Update(id, dto));
}
