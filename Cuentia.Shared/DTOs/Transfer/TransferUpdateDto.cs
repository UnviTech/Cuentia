using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.Transfer;

public class TransferUpdateDto : MovementUpdateDto
{
    /// <summary>
    /// 1 si el dinero entra en la cuenta, 2 si sale.
    /// </summary>
    [EnumDataType(typeof(TransferDirection))]
    public TransferDirection? Direction { get; set; }

    [StringLength(55, MinimumLength = 1)]
    public string? Addressee { get; set; }

    [StringLength(55, MinimumLength = 1)]
    public string? Sender { get; set; }
}
