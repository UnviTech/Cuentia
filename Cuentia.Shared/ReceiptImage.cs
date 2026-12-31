namespace Cuentia.Shared;

/// <summary>
/// Límites y formatos del comprobante de un pago. La web y la API comprueban lo mismo.
/// </summary>
public static class ReceiptImage
{
    public const int MaxBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Tipo de la imagen según sus primeros bytes, o null si no es JPEG, PNG ni WebP. No se fía de lo que diga quien la envía.
    /// </summary>
    public static string? ContentTypeOf(ReadOnlySpan<byte> content) => content switch
    {
        [0xFF, 0xD8, 0xFF, ..] => "image/jpeg",
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] => "image/png",
        [0x52, 0x49, 0x46, 0x46, _, _, _, _, 0x57, 0x45, 0x42, 0x50, ..] => "image/webp",
        _ => null
    };
}
