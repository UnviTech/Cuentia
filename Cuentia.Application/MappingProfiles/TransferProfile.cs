using Cuentia.Application.DTOs.Transfer;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class TransferProfile : Profile
{
    public TransferProfile()
    {
        CreateMap<Transfer, TransferReadDto>().ReverseMap();
        CreateMap<Transfer, TransferReadWithRelationsDto>().ReverseMap();
        CreateMap<TransferCreateDto, Transfer>().ReverseMap();
        CreateMap<TransferUpdateDto, Transfer>().ReverseMap();
    }
}
