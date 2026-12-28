using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Iconos propios, de trazo redondo como los arcos del logo.
/// </summary>
public partial class Icon
{
    /// <summary>
    /// Nombre de la categoría en la API o de un icono de la interfaz.
    /// </summary>
    [Parameter, EditorRequired] public string? Name { get; set; }

    private string Path => Name switch
    {
        "Food" => "M7 3v6a2.500 2.500 0 0 0 5 0V3M9.500 11.500V21M17.500 21V3c-2 1-3 4-3 9h3",
        "Transport" => "M8 4h8a3 3 0 0 1 3 3v10H5V7a3 3 0 0 1 3-3zM5 11.500h14M8 17v3M16 17v3",
        "Utilities" => "M4 11l8-7 8 7v9H4zM10 20v-5h4v5",
        "Entertainment" => "M4 7h16v3a2 2 0 0 0 0 4v3H4v-3a2 2 0 0 0 0-4zM14 7v10",
        "Health" => "M12 20S4 15 4 9a4 4 0 0 1 8-1 4 4 0 0 1 8 1c0 6-8 11-8 11z",
        "Education" => "M12 6.500C10 5 7 5 4 5v13c3 0 6 0 8 1.500 2-1.500 5-1.500 8-1.500V5c-3 0-6 0-8 1.500zM12 6.500v13",
        "Shopping" => "M5 8h14l1 12H4zM9 8V6.500a3 3 0 0 1 6 0V8",
        "entra" => "M12 4v15M5.500 12.500L12 19l6.500-6.500",
        "sale" => "M12 20V5M5.500 11.500L12 5l6.500 6.500",
        "movimientos" => "M5 20v-6M12 20V4M19 20v-9",
        "previstos" => "M7 5h10a3 3 0 0 1 3 3v9a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3V8a3 3 0 0 1 3-3zM4 10.500h16M8.500 3v3.500M15.500 3v3.500",
        "grupos" => "M17 7a7 7 0 0 0-11.800 3M17 17a7 7 0 0 1-11.800-3M12 12h.01",
        "cuentas" => "M6 5h12a3 3 0 0 1 3 3v8a3 3 0 0 1-3 3H6a3 3 0 0 1-3-3V8a3 3 0 0 1 3-3zM3 10h18",
        "mas" => "M12 5v14M5 12h14",
        "cerrar" => "M6 6l12 12M18 6L6 18",
        "usuario" => "M12 4a4 4 0 0 1 0 8 4 4 0 0 1 0-8zM4.500 20.500c0-3.500 3-5.500 7.500-5.500s7.500 2 7.500 5.500",
        "salir" => "M10 4H7a3 3 0 0 0-3 3v10a3 3 0 0 0 3 3h3M10 12h10.500M16 7.500l4.500 4.500-4.500 4.500",
        "desplegar" => "M6 9.500l6 6 6-6",
        "mostrar" => "M2.500 12C5 7.500 8 5.500 12 5.500s7 2 9.500 6.500c-2.500 4.500-5.500 6.500-9.500 6.500S5 16.500 2.500 12zM12 9a3 3 0 0 1 0 6 3 3 0 0 1 0-6z",
        "ocultar" => "M2.500 12C5 7.500 8 5.500 12 5.500s7 2 9.500 6.500c-2.500 4.500-5.500 6.500-9.500 6.500S5 16.500 2.500 12zM12 9a3 3 0 0 1 0 6 3 3 0 0 1 0-6zM4 20L20 4",
        "anterior" => "M15 5l-7 7 7 7",
        "siguiente" => "M9 5l7 7-7 7",
        "admin" => "M12 3l7.500 3v5.500c0 4.500-3 8-7.500 9.500-4.500-1.500-7.500-5-7.500-9.500V6zM9 12l2.200 2.200L15.200 10",
        _ => "M5.500 12h.01M12 12h.01M18.500 12h.01"
    };
}
