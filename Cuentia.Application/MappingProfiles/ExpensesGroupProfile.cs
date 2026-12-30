using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Application.MappingProfiles;

public class ExpensesGroupProfile : Profile
{
    public ExpensesGroupProfile()
    {
        CreateMap<ExpensesGroup, ExpensesGroupReadDto>().ReverseMap();
        CreateMap<ExpensesGroup, ExpensesGroupReadWithRelationsDto>().ReverseMap();
        CreateMap<ExpensesGroupCreateDto, ExpensesGroup>().ReverseMap();
    }
}
