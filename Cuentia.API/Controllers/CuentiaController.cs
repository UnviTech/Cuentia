using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Common;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

/// <summary>
/// Endpoints que comparten los recursos. Exige sesión: los controladores que heredan también.
/// </summary>
[ApiController]
[Authorize]
public abstract class CuentiaController<TService, TRead, TCreate> : ControllerBase
    where TService : ICuentiaService<TRead, TCreate>
    where TRead : ReadDtoBase
{
    protected readonly TService _service;

    protected CuentiaController(TService service) => _service = service;

    /// <summary>
    /// Obtiene todos los que puede ver el usuario autenticado.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TRead>>> GetAll() => Ok(await _service.GetAll());

    /// <summary>
    /// Obtiene uno por ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TRead>> GetOne(int id) => Ok(await _service.GetOne(id));

    /// <summary>
    /// Crea uno nuevo. Responde 201 con el recurso creado.
    /// </summary>
    [HttpPost]
    public virtual async Task<ActionResult<TRead>> Create([FromBody] TCreate dto)
    {
        var created = await _service.Create(dto);
        return CreatedAtAction(nameof(GetOne), new { id = created.ID }, created);
    }

    /// <summary>
    /// Elimina uno por ID. Responde 204.
    /// </summary>
    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent();
    }
}

/// <summary>
/// Añade la consulta con los datos relacionados.
/// </summary>
public abstract class CuentiaController<TService, TRead, TRelations, TCreate> : CuentiaController<TService, TRead, TCreate>
    where TService : ICuentiaService<TRead, TRelations, TCreate>
    where TRead : ReadDtoBase
{
    protected CuentiaController(TService service) : base(service) { }

    /// <summary>
    /// Obtiene uno por ID con sus datos relacionados.
    /// </summary>
    [HttpGet("{id}/relations")]
    public async Task<ActionResult<TRelations>> GetOneWithRelations(int id) => Ok(await _service.GetOneWithRelations(id));
}
