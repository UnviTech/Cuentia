using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Comprobante de un pago. La imagen se pide al abrirlo, no con el grupo.
/// </summary>
public partial class ReceiptView
{
    [Inject] private ApiClient Api { get; set; } = null!;

    [Parameter, EditorRequired] public SettlementReadDto Settlement { get; set; } = null!;

    private string? source, error;
    private bool busy;

    private async Task Toggle()
    {
        error = null;
        if (source is not null)
        {
            source = null;
            return;
        }

        busy = true;
        try
        {
            var receipt = await Api.Get<SettlementReceiptReadDto>($"expenses-groups/{Settlement.ExpensesGroupID}/settlements/{Settlement.ID}/receipt");
            // la petición lleva el token: un <img> no podría pedirla por su cuenta
            source = $"data:{receipt.ContentType};base64,{Convert.ToBase64String(receipt.Content)}";
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }
}
