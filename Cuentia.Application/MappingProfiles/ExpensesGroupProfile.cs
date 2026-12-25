using Cuentia.Application.DTOs.ExpensesGroup;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class ExpensesGroupProfile : Profile
{
    public ExpensesGroupProfile()
    {
        CreateMap<ExpensesGroup, ExpensesGroupReadDto>().ReverseMap();
        CreateMap<ExpensesGroup, ExpensesGroupReadWithRelationsDto>().ReverseMap();
        CreateMap<ExpensesGroupCreateDto, ExpensesGroup>().ReverseMap();
        CreateMap<ExpensesGroupUpdateDto, ExpensesGroup>().ReverseMap();
    }
}
