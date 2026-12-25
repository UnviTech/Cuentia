using System;
using System.ComponentModel.DataAnnotations;

using Cuentia.Domain.Enums;

namespace Cuentia.Application.DTOs.Transfer;

public class TransferUpdateDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? Amount { get; set; }

    /// <summary>
    /// 1 si el dinero entra en la cuenta, 2 si sale.
    /// </summary>
    [EnumDataType(typeof(TransferDirection))]
    public TransferDirection? Direction { get; set; }

    [StringLength(2000, MinimumLength = 1)]
    public string? Description { get; set; }

    public int? CurrencyID { get; set; }

    public int? CategoryID { get; set; }

    public int? PaymentMethodID { get; set; }

    public int? AccountID { get; set; }

    public int? ExpensesGroupID { get; set; }

    [StringLength(55, MinimumLength = 1)]
    public string? Addressee { get; set; }

    [StringLength(55, MinimumLength = 1)]
    public string? Sender { get; set; }

    public DateTime? MovementDate { get; set; }
}
