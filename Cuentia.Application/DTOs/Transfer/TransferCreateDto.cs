using System;
using System.ComponentModel.DataAnnotations;

using Cuentia.Domain.Enums;

namespace Cuentia.Application.DTOs.Transfer;

public class TransferCreateDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    /// <summary>
    /// 1 si el dinero entra en la cuenta, 2 si sale.
    /// </summary>
    [Required]
    [EnumDataType(typeof(TransferDirection))]
    public TransferDirection? Direction { get; set; }

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = null!;


    public int CurrencyID { get; set; }

    public int CategoryID { get; set; }

    public int PaymentMethodID { get; set; }

    public int AccountID { get; set; }
    public int? ExpensesGroupID { get; set; }

    [Required]
    [StringLength(55)]
    public string Addressee { get; set; } = null!;

    [Required]
    [StringLength(55)]
    public string Sender { get; set; } = null!;

    public DateTime MovementDate { get; set; }
}
