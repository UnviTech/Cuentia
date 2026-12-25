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

    public decimal Amount { get; set; }

    [Required]
    [StringLength(255)]
    public string Provider { get; set; } = null!;

    public int UserID { get; set; }
}
