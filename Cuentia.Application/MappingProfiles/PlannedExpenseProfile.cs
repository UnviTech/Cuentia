using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Application.MappingProfiles;

public class PlannedExpenseProfile : Profile
{
    public PlannedExpenseProfile()
    {
        CreateMap<PlannedExpense, PlannedExpenseReadDto>();
        // el reparto lo calcula y comprueba ShareService
        CreateMap<PlannedExpenseCreateDto, PlannedExpense>()
            .ForMember(x => x.Shares, x => x.Ignore());
        CreateMap<PlannedExpenseShare, ShareDto>();
    }
}
