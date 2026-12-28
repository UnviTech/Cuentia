using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseReadDto : MovementReadDto
{
    /// <summary>
    /// Lo que le toca pagar a la persona del grupo que no es el autor. Nulo en un gasto personal.
    /// </summary>
    public decimal? PartnerShare { get; set; }
}
