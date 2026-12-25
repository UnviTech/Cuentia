using System;
using Cuentia.Application.DTOs.Common;

namespace Cuentia.Application.DTOs.ExpensesGroup;

public class ExpensesGroupReadDto : ReadDtoBase
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerID { get; set; }

    public int GuestID { get; set; }

    public int CategoryID { get; set; }
}
