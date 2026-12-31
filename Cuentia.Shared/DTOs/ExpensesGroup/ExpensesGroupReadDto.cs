using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.ExpensesGroup;

public class ExpensesGroupReadDto : ReadDtoBase
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerID { get; set; }

    public int GuestID { get; set; }

    public int CategoryID { get; set; }

    public List<GroupMemberReadDto> Members { get; set; } = new List<GroupMemberReadDto>();
}
