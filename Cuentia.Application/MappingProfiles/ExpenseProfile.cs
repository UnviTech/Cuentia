using Cuentia.Application.DTOs.Expense;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        CreateMap<Expense, ExpenseReadDto>().ReverseMap();
        CreateMap<Expense, ExpenseReadWithRelationsDto>().ReverseMap();
        CreateMap<ExpenseCreateDto, Expense>().ReverseMap();
        CreateMap<ExpenseUpdateDto, Expense>().ReverseMap();
    }
}
