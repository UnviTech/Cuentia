using System;

namespace Cuentia.Domain.Exceptions;

/// <summary>
/// Excepción que se lanza cuando un usuario no tiene permiso para acceder o modificar un recurso.
/// Corresponde al código HTTP 403 Forbidden.
/// </summary>
public class ForbiddenException : Exception
{
    #region Constructors
    /// <param name="message">Qué ha pasado, en inglés: va a los logs.</param>
    /// <param name="text">Frase de <c>Texts</c> para quien usa la app, en su idioma.</param>
    public ForbiddenException(string message, string text) : base(message) => Text = text;
    #endregion

    #region Properties
    public string Text { get; }
    #endregion
}
