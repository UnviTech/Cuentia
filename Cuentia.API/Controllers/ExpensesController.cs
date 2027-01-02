using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Expense;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/expenses")]
/// <summary>
/// Controller: Expenses
/// - Gestiona endpoints CRUD para gastos (expenses).
/// - Delegación a IExpenseService; el controlador actúa como capa de transporte HTTP.
/// </summary>
public class ExpensesController : CuentiaController<IExpenseService, ExpenseReadDto, ExpenseReadWithRelationsDto, ExpenseCreateDto>
{
    public ExpensesController(IExpenseService service) : base(service) { }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<ExpenseReadDto>> Update(int id, [FromBody] ExpenseUpdateDto dto) => Ok(await _service.Update(id, dto));
}
