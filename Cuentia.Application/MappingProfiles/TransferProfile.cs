using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Transfer;

namespace Cuentia.Application.MappingProfiles;

public class TransferProfile : Profile
{
    public TransferProfile()
    {
        CreateMap<Transfer, TransferReadDto>().ReverseMap();
        CreateMap<Transfer, TransferReadWithRelationsDto>().ReverseMap();
        CreateMap<TransferCreateDto, Transfer>().ReverseMap();
    }
}
