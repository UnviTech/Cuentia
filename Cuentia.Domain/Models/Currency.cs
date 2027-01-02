using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Currency : CatalogModel
{
    #region Properties
    public string CodeISO { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Symbol { get; set; } = null!;
    #endregion

    #region Related Properties
    public List<Account> Accounts { get; set; } = new List<Account>();
    #endregion
}