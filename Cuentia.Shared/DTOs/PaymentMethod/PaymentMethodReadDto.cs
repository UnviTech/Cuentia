using System;
using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.PaymentMethod;

public class PaymentMethodReadDto : ReadDtoBase
{
    public string MethodType { get; set; } = null!;

    public string ProviderName { get; set; } = null!;
}
