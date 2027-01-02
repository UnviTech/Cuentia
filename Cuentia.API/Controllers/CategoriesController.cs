using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.Category;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/categories")]
/// <summary>
/// Controller: Categories
/// - Gestiona endpoints CRUD para categorías.
/// - Controlador delgado que delega la lógica a ICategoryService.
/// - Devuelve DTOs y códigos HTTP estandarizados.
/// </summary>
public class CategoriesController : CatalogController<ICategoryService, CategoryReadDto, CategoryReadWithRelationsDto, CategoryCreateDto>
{
    public CategoriesController(ICategoryService service) : base(service) { }
}
