using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Lo que le toca a un miembro del grupo en un gasto.
/// </summary>
public class ShareDto
{
    public int UserID { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }
}
