using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class PaymentMethod : CatalogModel
{
    #region Properties
    public string MethodType { get; set; } = null!;
    public string ProviderName { get; set; } = null!;
    #endregion
}
