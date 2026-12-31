using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseCreateDto : MovementCreateDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, a partes iguales entre todos. Sin grupo no se tiene en cuenta.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
