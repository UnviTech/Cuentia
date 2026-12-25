using System;
using System.ComponentModel.DataAnnotations;

namespace Cuentia.Application.DTOs.Account;

public class AccountUpdateDto
{
    [StringLength(255, MinimumLength = 1)]
    public string? AccountName { get; set; }

    [StringLength(34, MinimumLength = 1)]
    public string? IBAN { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? Amount { get; set; }

    /// <summary>
    /// Solo se puede cambiar mientras la cuenta no tenga movimientos.
    /// </summary>
    public int? CurrencyID { get; set; }

    [StringLength(255, MinimumLength = 1)]
    public string? Provider { get; set; }
}
