using System;
using Cuentia.Application.DTOs.Common;

namespace Cuentia.Application.DTOs.PaymentMethod;

public class PaymentMethodReadDto : ReadDtoBase
{
    public string MethodType { get; set; } = null!;

    public string ProviderName { get; set; } = null!;
}
