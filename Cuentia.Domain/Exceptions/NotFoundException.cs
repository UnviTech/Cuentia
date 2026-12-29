using System;

namespace Cuentia.Domain.Exceptions;

/// <summary>
/// Excepción que se lanza cuando un recurso solicitado no se encuentra en la base de datos.
/// Corresponde al código HTTP 404 Not Found.
/// </summary>
public class NotFoundException : Exception
{
    #region Constructors
    /// <param name="message">Qué ha pasado, en inglés: va a los logs.</param>
    /// <param name="text">Frase de <c>Texts</c> para quien usa la app, en su idioma.</param>
    public NotFoundException(string message, string text) : base(message) => Text = text;
    #endregion

    #region Properties
    public string Text { get; }
    #endregion
}
