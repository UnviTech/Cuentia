namespace Cuentia.Domain.Models.Common;

/// <summary>
/// Lo que le toca a una persona en un gasto de grupo. Todas las partes suman el importe del gasto.
/// </summary>
public abstract class Share : BaseModel
{
    #region Properties
    public decimal Amount { get; set; }
    #endregion

    #region Related Properties
    public int UserID { get; set; }
    public User? User { get; set; }
    #endregion
}
