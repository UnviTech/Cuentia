using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Account;

namespace Cuentia.Application.MappingProfiles;

public class AccountProfile : CuentiaProfile<Account, AccountReadDto, AccountReadWithRelationsDto, AccountCreateDto>;
