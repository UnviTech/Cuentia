using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Account;

namespace Cuentia.Application.MappingProfiles;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<Account, AccountReadDto>().ReverseMap();
        CreateMap<Account, AccountReadWithRelationsDto>().ReverseMap();
        CreateMap<AccountCreateDto, Account>().ReverseMap();
    }
}
