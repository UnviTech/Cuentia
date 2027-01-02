using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Application.MappingProfiles;

public class ExpenseProfile : CuentiaProfile<Expense, ExpenseReadDto, ExpenseReadWithRelationsDto, ExpenseCreateDto>
{
    public ExpenseProfile()
    {
        // el reparto lo calcula y comprueba ShareService
        CreateMapping.ForMember(x => x.Shares, x => x.Ignore());
        CreateMap<ExpenseShare, ShareDto>();
    }
}
