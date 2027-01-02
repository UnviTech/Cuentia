using Cuentia.Application.Interfaces;
using Cuentia.Domain.Constants;
using Cuentia.Shared.DTOs.Common;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

/// <summary>
/// Catálogos: todos los consultan, pero solo los administradores crean y eliminan.
/// </summary>
public abstract class CatalogController<TService, TRead, TRelations, TCreate> : CuentiaController<TService, TRead, TRelations, TCreate>
    where TService : ICuentiaService<TRead, TRelations, TCreate>
    where TRead : ReadDtoBase
{
    protected CatalogController(TService service) : base(service) { }

    /// <inheritdoc/>
    [Authorize(Roles = AppRoles.Admin)]
    public override Task<ActionResult<TRead>> Create([FromBody] TCreate dto) => base.Create(dto);

    /// <inheritdoc/>
    [Authorize(Roles = AppRoles.Admin)]
    public override Task<IActionResult> Delete(int id) => base.Delete(id);
}
