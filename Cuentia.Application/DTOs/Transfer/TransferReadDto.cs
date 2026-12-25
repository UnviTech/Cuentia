using System;
using Cuentia.Application.DTOs.Common;

using Cuentia.Domain.Enums;

namespace Cuentia.Application.DTOs.Transfer;

public class TransferReadDto : ReadDtoBase
{
    public decimal Amount { get; set; }

    /// <summary>
    /// Incoming si el dinero entra en la cuenta, Outgoing si sale.
    /// </summary>
    public TransferDirection? Direction { get; set; }

    public string Description { get; set; } = null!;

    public int UserID { get; set; }

    public int CurrencyID { get; set; }

    public int CategoryID { get; set; }

    public int PaymentMethodID { get; set; }

    public int AccountID { get; set; }
    public int? ExpensesGroupID { get; set; }

    public string Addressee { get; set; } = null!;

    public string Sender { get; set; } = null!;

    public DateTime MovementDate { get; set; }
}
