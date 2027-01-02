using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.Resources;

namespace Cuentia.Application.MappingProfiles;

public class ExpensesGroupProfile : CuentiaProfile<ExpensesGroup, ExpensesGroupReadDto, ExpensesGroupReadWithRelationsDto, ExpensesGroupCreateDto>
{
    public ExpensesGroupProfile()
    {
        CreateMap<GroupMember, GroupMemberReadDto>()
            .ForMember(x => x.UserName, x => x.MapFrom(m => m.User!.UserName ?? Texts.DeletedUser));
    }
}
