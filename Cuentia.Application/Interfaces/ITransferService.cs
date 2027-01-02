using Cuentia.Shared.DTOs.Transfer;

namespace Cuentia.Application.Interfaces;

public interface ITransferService : ICuentiaService<TransferReadDto, TransferReadWithRelationsDto, TransferCreateDto>
{
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<TransferReadDto> Update(int ID, TransferUpdateDto dto);
}
