using System;
using Cuentia.Application.DTOs.Common;

namespace Cuentia.Application.DTOs.Account;

public class AccountReadDto : ReadDtoBase
{
    public string AccountName { get; set; } = null!;

    public string IBAN { get; set; } = null!;

    public decimal Amount { get; set; }

    public int CurrencyID { get; set; }

    public string Provider { get; set; } = null!;

    public int UserID { get; set; }
}
