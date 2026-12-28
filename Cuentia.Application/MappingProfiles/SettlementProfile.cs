using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class SettlementProfile : Profile
{
    public SettlementProfile()
    {
        CreateMap<Settlement, SettlementReadDto>()
            .ForMember(x => x.PayerConfirmed, x => x.MapFrom(s => s.Transfers.Any(t => t.UserID == s.PayerID)))
            .ForMember(x => x.PayeeConfirmed, x => x.MapFrom(s => s.Transfers.Any(t => t.UserID == s.PayeeID)));
    }
}
