using Cuentia.Shared.DTOs.User;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Constants;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
/// <summary>
/// Controller: Users
/// - Exposición de endpoints CRUD para la entidad User.
/// - Actúa como capa de transporte HTTP: valida DTOs, aplica autorizaciones y delega la lógica a IUserService.
/// - Devuelve DTOs y códigos HTTP estandarizados (200/201/204/4xx/5xx).
/// </summary>
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service) => _service = service;

    /// <summary>
    /// Obtiene todos los usuarios.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserWithRoleReadDto>>> GetAll() => Ok(await _service.GetAll());

    /// <summary>
    /// Obtiene un usuario por ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserReadDto>> GetOne(int id) => Ok(await _service.GetOne(id));

    /// <summary>
    /// Obtiene un usuario por ID con sus relaciones (Accounts, Expenses).
    /// </summary>
    [HttpGet("{id}/relations")]
    public async Task<ActionResult<UserReadWithRelationsDto>> GetOneWithRelations(int id) => Ok(await _service.GetOneWithRelations(id));

    /// <summary>
    /// Busca un usuario por su email exacto, para obtener el ID con el que invitarlo a un grupo.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<UserReadDto>> GetByEmail([FromQuery] string email) => Ok(await _service.GetByEmail(email));

    /// <summary>
    /// Obtiene el usuario actual
    /// </summary>
    [HttpGet("current")]
    public async Task<ActionResult<UserWithRoleReadDto>> GetCurrentUser() => Ok(await _service.GetCurrentUser());

    /// <summary>
    /// Crea un nuevo usuario. El UserName se genera automáticamente a partir del email si no se suministra.
    /// - Devuelve 201 con el recurso creado.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<ActionResult<UserReadDto>> Create([FromBody] UserCreateDto dto)
    {
        var created = await _service.Create(dto);
        return CreatedAtAction(nameof(GetOne), new { id = created.ID }, created);
    }

    /// <summary>
    /// Elimina un usuario por ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent();
    }

    /// <summary>
    /// Actualiza el idioma del usuario
    /// </summary>
    /// <param name="ID">ID del usuario</param>
    /// <param name="languageID">ID del lenguaje</param>
    [HttpPut("{ID}")]
    public async Task<IActionResult> UpdateLanguage(int ID, [FromBody] int languageID)
    {
        await _service.UpdateLanguage(ID, languageID);
        return Ok();
    }

    /// <summary>
    /// Otorga el rol de administrador a un usuario.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id}/admin")]
    public async Task<IActionResult> SetAdminRole(int id)
    {
        await _service.SetAdminRole(id);
        return Ok();
    }

    /// <summary>
    /// Quita el rol de administrador a un usuario.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id}/admin")]
    public async Task<IActionResult> RemoveAdminRole(int id)
    {
        await _service.RemoveAdminRole(id);
        return Ok();
    }
}
