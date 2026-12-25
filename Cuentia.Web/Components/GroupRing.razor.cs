using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// La C del logo hecha gráfica: cada arco mide lo que ha pagado cada persona y la moneda es lo que comparten.
/// </summary>
public partial class GroupRing
{
    [Parameter] public decimal Mine { get; set; }
    [Parameter] public decimal Theirs { get; set; }

    private const string FromMine = "M74 26A34 34 0 1 0 74 74";
    private const string FromTheirs = "M74 74A34 34 0 1 1 74 26";

    private decimal Total => Mine + Theirs;

    // si han pagado los dos, queda un hueco entre los arcos para que no se pisen las puntas redondas
    private string Length(decimal part)
    {
        var available = Mine > 0 && Theirs > 0 ? 87 : 100;
        return Math.Max(0.1m, available * part / Total).ToString("0.##", CultureInfo.InvariantCulture);
    }
}
