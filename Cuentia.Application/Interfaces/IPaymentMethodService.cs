using Cuentia.Application.DTOs.PaymentMethod;

namespace Cuentia.Application.Interfaces;

public interface IPaymentMethodService
{
    Task<IEnumerable<PaymentMethodReadDto>> GetAll();
    Task<PaymentMethodReadDto> GetOne(int ID);
    Task<PaymentMethodReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<PaymentMethodReadDto> Create(PaymentMethodCreateDto dto);
    Task Delete(int ID);
}
