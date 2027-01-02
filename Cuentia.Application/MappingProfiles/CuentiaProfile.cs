using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

/// <summary>
/// Conversiones que comparten los recursos: el modelo al DTO que se devuelve y el DTO de alta al modelo.
/// </summary>
public abstract class CuentiaProfile<TModel, TRead, TCreate> : Profile
{
    /// <summary>
    /// Para que un recurso indique lo que no se copia tal cual al crearlo.
    /// </summary>
    protected IMappingExpression<TCreate, TModel> CreateMapping { get; }

    protected CuentiaProfile()
    {
        CreateMap<TModel, TRead>();
        CreateMapping = CreateMap<TCreate, TModel>();
    }
}

/// <summary>
/// Añade el DTO con los datos relacionados.
/// </summary>
public abstract class CuentiaProfile<TModel, TRead, TRelations, TCreate> : CuentiaProfile<TModel, TRead, TCreate>
{
    protected CuentiaProfile() => CreateMap<TModel, TRelations>();
}
