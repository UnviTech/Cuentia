using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Transfer;

namespace Cuentia.Application.MappingProfiles;

public class TransferProfile : CuentiaProfile<Transfer, TransferReadDto, TransferReadWithRelationsDto, TransferCreateDto>;
