using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Settlement;

namespace Cuentia.Application.MappingProfiles;

public class SettlementProfile : Profile
{
    public SettlementProfile()
    {
        CreateMap<Settlement, SettlementReadDto>()
            .ForMember(x => x.PayerConfirmed, x => x.MapFrom(s => s.Transfers.Any(t => t.UserID == s.PayerID)))
            .ForMember(x => x.PayeeConfirmed, x => x.MapFrom(s => s.Transfers.Any(t => t.UserID == s.PayeeID)))
            .ForMember(x => x.HasReceipt, x => x.MapFrom(s => s.ReceiptContentType != null));
    }
}
