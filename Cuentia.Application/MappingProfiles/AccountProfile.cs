using Cuentia.Application.DTOs.Account;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<Account, AccountReadDto>().ReverseMap();
        CreateMap<Account, AccountReadWithRelationsDto>().ReverseMap();
        CreateMap<AccountCreateDto, Account>().ReverseMap();
        CreateMap<AccountUpdateDto, Account>().ReverseMap();
    }
}
