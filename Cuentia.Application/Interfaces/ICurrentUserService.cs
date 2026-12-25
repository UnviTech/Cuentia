using Cuentia.Domain.Exceptions;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Datos del usuario autenticado, leídos de su token JWT.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// ID del usuario autenticado.
    /// </summary>
    /// <exception cref="ForbiddenException">Si la petición no tiene un usuario válido.</exception>
    int ID { get; }
}
