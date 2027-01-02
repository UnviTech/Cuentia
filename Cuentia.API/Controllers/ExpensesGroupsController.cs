using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.ExpensesGroup;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/expenses-groups")]
/// <summary>
/// Controller: ExpensesGroups
/// - Gestiona endpoints CRUD para grupos de gastos.
/// - Controlador delgado que delega la lógica a IExpensesGroupService.
/// - Devuelve DTOs y códigos HTTP estandarizados.
/// </summary>
public class ExpensesGroupsController : CuentiaController<IExpensesGroupService, ExpensesGroupReadDto, ExpensesGroupReadWithRelationsDto, ExpensesGroupCreateDto>
{
    private readonly IGroupMemberService _members;

    public ExpensesGroupsController(IExpensesGroupService service, IGroupMemberService members) : base(service)
    {
        _members = members;
    }

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<ExpensesGroupReadDto>> Update(int id, [FromBody] ExpensesGroupUpdateDto dto) => Ok(await _service.Update(id, dto));

    /// <summary>
    /// Obtiene las invitaciones a grupos que el usuario autenticado no ha respondido.
    /// </summary>
    [HttpGet("invitations")]
    public async Task<ActionResult<IEnumerable<GroupInvitationReadDto>>> GetInvitations() => Ok(await _members.GetInvitations());

    /// <summary>
    /// Invita a una persona por su correo. Solo el propietario.
    /// </summary>
    [HttpPost("{id}/members")]
    public async Task<ActionResult<GroupMemberReadDto>> Invite(int id, [FromBody] GroupInviteDto dto)
    {
        var invited = await _members.Invite(id, dto);
        return CreatedAtAction(nameof(GetOne), new { id }, invited);
    }

    /// <summary>
    /// Acepta la invitación a un grupo.
    /// </summary>
    [HttpPost("{id}/join")]
    public async Task<ActionResult<ExpensesGroupReadDto>> Join(int id)
    {
        await _members.Join(id);
        return Ok(await _service.GetOne(id));
    }

    /// <summary>
    /// Sale del grupo, rechaza la invitación propia o, si es el propietario, retira la de otra persona.
    /// </summary>
    [HttpDelete("{id}/members/{userID}")]
    public async Task<IActionResult> RemoveMember(int id, int userID)
    {
        await _members.Remove(id, userID);
        return NoContent();
    }
}
