using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.Resources;

namespace Cuentia.Application.MappingProfiles;

public class ExpensesGroupProfile : Profile
{
    public ExpensesGroupProfile()
    {
        CreateMap<ExpensesGroup, ExpensesGroupReadDto>();
        CreateMap<ExpensesGroup, ExpensesGroupReadWithRelationsDto>();
        CreateMap<ExpensesGroupCreateDto, ExpensesGroup>().ReverseMap();
        CreateMap<GroupMember, GroupMemberReadDto>()
            .ForMember(x => x.UserName, x => x.MapFrom(m => m.User!.UserName ?? Texts.DeletedUser));
    }
}
