using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Application.MappingProfiles;

public class PlannedExpenseProfile : Profile
{
    public PlannedExpenseProfile()
    {
        CreateMap<PlannedExpense, PlannedExpenseReadDto>();
        CreateMap<PlannedExpenseCreateDto, PlannedExpense>();
    }
}
