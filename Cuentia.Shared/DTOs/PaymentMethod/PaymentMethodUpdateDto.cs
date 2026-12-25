using System;
using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.PaymentMethod;

public class PaymentMethodUpdateDto
{
    [StringLength(55)]
    public string? MethodType { get; set; }

    [StringLength(255)]
    public string? ProviderName { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
