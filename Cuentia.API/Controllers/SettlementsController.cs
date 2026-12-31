using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Settlement;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[ApiController]
[Route("api/expenses-groups/{groupID}/settlements")]
[Authorize]
/// <summary>
/// Controller: Settlements
/// - Gestiona los pagos con los que se salda la deuda de un grupo. Se consultan con las relaciones del grupo.
/// - Delegación a ISettlementService; el controlador actúa como capa de transporte HTTP.
/// </summary>
public class SettlementsController : ControllerBase
{
    private readonly ISettlementService _service;

    public SettlementsController(ISettlementService service) => _service = service;

    /// <summary>
    /// Registra un pago, total o parcial, y ajusta el saldo de quien lo registra.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SettlementReadDto>> Create(int groupID, [FromBody] SettlementCreateDto dto)
    {
        var created = await _service.Create(groupID, dto);
        return CreatedAtAction(nameof(ExpensesGroupsController.GetOneWithRelations), "ExpensesGroups", new { id = groupID }, created);
    }

    /// <summary>
    /// Obtiene la imagen del comprobante de un pago.
    /// </summary>
    [HttpGet("{id}/receipt")]
    public async Task<ActionResult<SettlementReceiptReadDto>> GetReceipt(int groupID, int id) => Ok(await _service.GetReceipt(groupID, id));

    /// <summary>
    /// Confirma el pago que registró la otra persona y ajusta el saldo propio.
    /// </summary>
    [HttpPost("{id}/confirm")]
    public async Task<ActionResult<SettlementReadDto>> Confirm(int groupID, int id, [FromBody] SettlementConfirmDto dto) => Ok(await _service.Confirm(groupID, id, dto));

    /// <summary>
    /// Deshace un pago y sus efectos en los saldos.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int groupID, int id)
    {
        await _service.Delete(groupID, id);
        return NoContent();
    }
}
