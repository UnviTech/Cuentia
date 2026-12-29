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
    /// Lo que pone quien no ha pagado, si el gasto no va a medias.
    /// </summary>
    [Parameter] public string? Split { get; set; }

    private string Text => Movement is TransferReadDto x
        ? string.Format(Texts.SentTo, x.Sender, x.Addressee, x.Description)
        : Movement.Description;
}
