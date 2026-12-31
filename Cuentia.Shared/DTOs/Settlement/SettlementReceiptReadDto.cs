namespace Cuentia.Shared.DTOs.Settlement;

/// <summary>
/// Imagen del comprobante de un pago. En JSON, el contenido viaja en Base64.
/// </summary>
public class SettlementReceiptReadDto
{
    public string ContentType { get; set; } = null!;

    public byte[] Content { get; set; } = null!;
}
