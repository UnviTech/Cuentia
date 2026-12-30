using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[ApiController]
[Route("api/planned-expenses")]
[Authorize]
/// <summary>
/// Controller: PlannedExpenses
/// - Gestiona endpoints CRUD para gastos previstos y la confirmación de su pago.
/// - Delegación a IPlannedExpenseService; el controlador actúa como capa de transporte HTTP.
/// </summary>
public class PlannedExpensesController : ControllerBase
{
    private readonly IPlannedExpenseService _service;

    public PlannedExpensesController(IPlannedExpenseService service) => _service = service;

    /// <summary>
    /// Obtiene los gastos previstos propios y los de los grupos en los que participa el usuario.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlannedExpenseReadDto>>> GetAll() => Ok(await _service.GetAll());

    /// <summary>
    /// Obtiene un gasto previsto por ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PlannedExpenseReadDto>> GetOne(int id) => Ok(await _service.GetOne(id));

    /// <summary>
    /// Crea un gasto previsto. No cambia el saldo de la cuenta.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PlannedExpenseReadDto>> Create([FromBody] PlannedExpenseCreateDto dto)
    {
        var created = await _service.Create(dto);
        return CreatedAtAction(nameof(GetOne), new { id = created.ID }, created);
    }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<PlannedExpenseReadDto>> Update(int id, [FromBody] PlannedExpenseUpdateDto dto) => Ok(await _service.Update(id, dto));

    /// <summary>
    /// Elimina un gasto previsto por ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent();
    }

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
