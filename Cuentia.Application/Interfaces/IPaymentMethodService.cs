using Cuentia.Shared.DTOs.PaymentMethod;

namespace Cuentia.Application.Interfaces;

public interface IPaymentMethodService : ICuentiaService<PaymentMethodReadDto, PaymentMethodReadWithRelationsDto, PaymentMethodCreateDto>;
