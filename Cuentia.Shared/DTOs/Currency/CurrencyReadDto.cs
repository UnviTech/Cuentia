using System;
using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Currency;

public class CurrencyReadDto : ReadDtoBase
{
    public string CodeISO { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Symbol { get; set; } = null!;
}
