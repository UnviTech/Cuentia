using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.Transfer;

public class TransferCreateDto : MovementCreateDto
{
    /// <summary>
    /// 1 si el dinero entra en la cuenta, 2 si sale.
    /// </summary>
    [Required]
    [EnumDataType(typeof(TransferDirection))]
    public TransferDirection? Direction { get; set; }

    [Required]
    [StringLength(55)]
    public string Addressee { get; set; } = null!;

    [Required]
    [StringLength(55)]
    public string Sender { get; set; } = null!;
}
