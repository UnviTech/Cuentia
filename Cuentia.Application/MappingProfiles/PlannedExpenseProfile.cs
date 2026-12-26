using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class PlannedExpenseProfile : Profile
{
    public PlannedExpenseProfile()
    {
        CreateMap<PlannedExpense, PlannedExpenseReadDto>();
        CreateMap<PlannedExpenseCreateDto, PlannedExpense>();
    }
}
