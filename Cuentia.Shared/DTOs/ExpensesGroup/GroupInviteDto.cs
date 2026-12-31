using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.ExpensesGroup;

/// <summary>
/// Persona a la que se invita. Necesita tener ya su cuenta en Cuentia.
/// </summary>
public class GroupInviteDto
{
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = null!;
}
