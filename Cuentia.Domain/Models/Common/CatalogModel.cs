namespace Cuentia.Domain.Models.Common;

/// <summary>
/// Dato que mantienen los administradores y eligen todos al apuntar un movimiento: categorías, monedas y métodos de pago.
/// </summary>
public abstract class CatalogModel : BaseModel
{
    #region Related Properties
    public List<Expense> Expenses { get; set; } = new List<Expense>();
    public List<Transfer> Transfers { get; set; } = new List<Transfer>();
    #endregion
}
