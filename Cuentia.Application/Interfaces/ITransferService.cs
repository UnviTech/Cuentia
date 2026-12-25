using Cuentia.Application.DTOs.Transfer;

namespace Cuentia.Application.Interfaces;

public interface ITransferService
{
    Task<IEnumerable<TransferReadDto>> GetAll();
    Task<TransferReadDto> GetOne(int ID);
    Task<TransferReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<TransferReadDto> Create(TransferCreateDto dto);
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<TransferReadDto> Update(int ID, TransferUpdateDto dto);

    Task Delete(int ID);
}
