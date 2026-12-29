using System;

namespace Cuentia.Domain.Exceptions;

/// <summary>
/// Excepción que se lanza cuando los datos proporcionados en una solicitud son inválidos o incompletos.
/// Corresponde al código HTTP 400 Bad Request.
/// </summary>
public class BadRequestException : Exception
{
    #region Constructors
    /// <param name="message">Qué ha pasado, en inglés: va a los logs.</param>
    /// <param name="text">Frase de <c>Texts</c> para quien usa la app, en su idioma.</param>
    public BadRequestException(string message, string text) : base(message) => Text = text;
    #endregion

    #region Properties
    public string Text { get; }
    #endregion
}
