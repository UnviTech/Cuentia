using Cuentia.Application.Interfaces;
using Cuentia.Shared.DTOs.PaymentMethod;

using Microsoft.AspNetCore.Mvc;

namespace Cuentia.API.Controllers;

[Route("api/payment-methods")]
/// <summary>
/// Controller: PaymentMethods
/// - CRUD para métodos de pago.
/// - Controlador delgado que valida entrada y delega a IPaymentMethodService.
/// </summary>
public class PaymentMethodsController : CatalogController<IPaymentMethodService, PaymentMethodReadDto, PaymentMethodReadWithRelationsDto, PaymentMethodCreateDto>
{
    public PaymentMethodsController(IPaymentMethodService service) : base(service) { }
}
