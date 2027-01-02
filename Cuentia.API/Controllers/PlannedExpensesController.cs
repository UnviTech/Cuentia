using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/planned-expenses")]
/// <summary>
/// Controller: PlannedExpenses
/// - Gestiona endpoints CRUD para gastos previstos y la confirmación de su pago.
/// - Delegación a IPlannedExpenseService; el controlador actúa como capa de transporte HTTP.
/// </summary>
public class PlannedExpensesController : CuentiaController<IPlannedExpenseService, PlannedExpenseReadDto, PlannedExpenseCreateDto>
{
    public PlannedExpensesController(IPlannedExpenseService service) : base(service) { }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<PlannedExpenseReadDto>> Update(int id, [FromBody] PlannedExpenseUpdateDto dto) => Ok(await _service.Update(id, dto));

    /// <summary>
    /// Confirma el pago: crea el gasto, que descuenta el saldo, y pasa el previsto a su siguiente fecha.
    /// </summary>
    [HttpPost("{id}/pay")]
    public async Task<ActionResult<ExpenseReadDto>> Pay(int id, [FromBody] PlannedExpensePayDto dto)
    {
        var paid = await _service.Pay(id, dto);
        return CreatedAtAction(nameof(ExpensesController.GetOne), "Expenses", new { id = paid.ID }, paid);
    }
}
