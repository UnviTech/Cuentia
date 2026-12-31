using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Lo que dice cada globo en la conversación de un grupo.
/// </summary>
public partial class GroupMovement
{
    [Inject] private Store Store { get; set; } = null!;

    [Parameter, EditorRequired] public MovementReadDto Movement { get; set; } = null!;

    /// <summary>
    /// Quién lo pagó, para los lectores de pantalla: el color y el lado no se oyen.
    /// </summary>
    [Parameter, EditorRequired] public string PaidBy { get; set; } = "";

    /// <summary>
    /// Con más de dos personas el color no basta para saber quién ha pagado.
    /// </summary>
    [Parameter] public bool ShowPaidBy { get; set; }

    /// <summary>
    /// Lo que pone cada persona, si el gasto no va a partes iguales entre todas.
    /// </summary>
    [Parameter] public string? Split { get; set; }

    private string Text => Movement is TransferReadDto x
        ? string.Format(Texts.SentTo, x.Sender, x.Addressee, x.Description)
        : Movement.Description;
}
