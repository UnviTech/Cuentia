namespace Cuentia.Shared.DTOs.Settlement;

/// <summary>
/// Cuenta propia de la que sale o en la que entra el dinero.
/// </summary>
public class SettlementConfirmDto
{
    public int AccountID { get; set; }

    public int PaymentMethodID { get; set; }
}
