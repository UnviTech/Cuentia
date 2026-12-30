using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Application.MappingProfiles;

public class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        CreateMap<Expense, ExpenseReadDto>().ReverseMap();
        CreateMap<Expense, ExpenseReadWithRelationsDto>().ReverseMap();
        CreateMap<ExpenseCreateDto, Expense>().ReverseMap();
    }
}
