using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Category : CatalogModel
{
    #region Properties

    /// <summary>
    /// Nombre descriptivo de la categoría (ej: Food, Transport, Utilities).
    /// </summary>
    public string Name { get; set; } = null!;

    #endregion

    #region Related Properties

    /// <summary>
    /// Colección de grupos de gastos asociados a esta categoría.
    /// </summary>
    public List<ExpensesGroup> ExpensesGroups { get; set; } = new List<ExpensesGroup>();

    #endregion
}
