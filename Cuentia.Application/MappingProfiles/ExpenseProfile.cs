using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Application.MappingProfiles;

public class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        CreateMap<Expense, ExpenseReadDto>();
        CreateMap<Expense, ExpenseReadWithRelationsDto>();
        // el reparto lo calcula y comprueba ShareService
        CreateMap<ExpenseCreateDto, Expense>()
            .ForMember(x => x.Shares, x => x.Ignore());
        CreateMap<ExpenseShare, ShareDto>();
    }
}
