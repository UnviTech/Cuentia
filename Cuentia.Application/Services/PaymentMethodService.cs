using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class PaymentMethodService : CatalogService<PaymentMethod, PaymentMethodReadDto, PaymentMethodReadWithRelationsDto, PaymentMethodCreateDto>, IPaymentMethodService
{
    #region Constructors
    public PaymentMethodService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<PaymentMethodService> logger)
        : base(context, mapper, currentUser, logger) { }
    #endregion

    #region Properties
    protected override string NotFoundText => Texts.PaymentMethodNotFound;
    #endregion

    #region Private Methods & Helpers
    protected override async Task EnsureUnique(PaymentMethodCreateDto dto)
    {
        if (await _context.PaymentMethods.AnyAsync(x => x.MethodType == dto.MethodType && x.ProviderName == dto.ProviderName))
            throw new BadRequestException("Payment method with same type and provider already exists.", Texts.PaymentMethodExists);
    }
    #endregion
}
