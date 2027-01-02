using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Application.MappingProfiles;

public class PlannedExpenseProfile : CuentiaProfile<PlannedExpense, PlannedExpenseReadDto, PlannedExpenseCreateDto>
{
    public PlannedExpenseProfile()
    {
        // el reparto lo calcula y comprueba ShareService
        CreateMapping.ForMember(x => x.Shares, x => x.Ignore());
        CreateMap<PlannedExpenseShare, ShareDto>();
    }
}
