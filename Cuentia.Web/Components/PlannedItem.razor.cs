using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Un gasto previsto en una lista: el día en que vence, qué es y cuánto cuesta.
/// </summary>
public partial class PlannedItem
{
    [Inject] private Store Store { get; set; } = null!;

    [Parameter, EditorRequired] public PlannedExpenseReadDto Planned { get; set; } = null!;

    /// <summary>
    /// Frase que se añade a la frecuencia y al grupo.
    /// </summary>
    [Parameter] public string? Detail { get; set; }

    private string Text
    {
        get
        {
            var text = Labels.Frequency(Planned.Frequency);
            // el día y el mes bastan salvo que falte casi un año
            if (Planned.MovementDate > DateTime.Today.AddMonths(11))
                text = string.Format(Texts.InYear, text, Planned.MovementDate.Year);
            if (Store.GroupName(Planned.ExpensesGroupID) is { } group)
                text = string.Format(Texts.ForGroup, text, group);
            return Detail is null ? text : $"{text}. {Detail}";
        }
    }
}
