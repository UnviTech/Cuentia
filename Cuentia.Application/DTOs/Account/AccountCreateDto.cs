using System.ComponentModel.DataAnnotations;

namespace Cuentia.Application.DTOs.Account;

public class AccountCreateDto
{
    [Required]
    [StringLength(255)]
    public string AccountName { get; set; } = null!;

    [Required]
    [StringLength(34)]
    public string IBAN { get; set; } = null!;

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Moneda del saldo.
    /// </summary>
    public int CurrencyID { get; set; }

    [Required]
    [StringLength(255)]
    public string Provider { get; set; } = null!;

}
