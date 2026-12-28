namespace Cuentia.Web.Services;

/// <summary>
/// Traduce los mensajes de la API, que están en inglés, a frases que dicen qué hacer.
/// </summary>
public static class ErrorText
{
    private static readonly (string Contains, string Text)[] Messages =
    [
        ("Invalid email or password", "El correo o la contraseña no coinciden. Tras cinco intentos, la cuenta se bloquea cinco minutos."),
        ("same email already exists", "Ya hay una cuenta con ese correo. Prueba a entrar."),
        ("is already taken", "Ese nombre ya está en uso. Elige otro."),
        ("can only contain letters or digits", "El nombre solo puede llevar letras sin tilde, números y los signos - . _ @ +"),
        ("Passwords must", "La contraseña necesita seis caracteres o más, con una mayúscula, una minúscula, un número y un signo."),
        ("same IBAN", "Ya hay una cuenta con ese IBAN."),
        ("currency cannot be changed", "La moneda no se puede cambiar porque la cuenta ya tiene movimientos o gastos previstos."),
        ("Enter the amount in that currency", "El movimiento y la cuenta deben usar la misma moneda."),
        ("related to other data", "No se puede eliminar porque tiene movimientos o gastos previstos. Elimínalos antes."),
        ("modified by another request", "Alguien ha cambiado este movimiento a la vez. Vuelve a cargar la página e inténtalo otra vez."),
        ("already been paid or rescheduled", "Ese pago ya está confirmado o ha cambiado de fecha. Vuelve a cargar la página."),
        ("Planned expense with ID", "Ese gasto ya no está previsto. Puede que ya se haya pagado: vuelve a cargar la página."),
        ("guest must be a different user", "Ese es tu correo. Escribe el de la otra persona."),
        ("User not found", "No hay nadie en Cuentia con ese correo. Pídele que cree su cuenta primero."),
        ("Amount must be greater", "Escribe un importe mayor que cero."),
        ("PartnerShare cannot be greater", "La parte de la otra persona no puede ser mayor que el importe."),
        ("exceeds the current debt", "La deuda ha cambiado o es menor que ese importe. Vuelve a cargar la página."),
        ("already confirmed this settlement", "Ya habías confirmado este pago. Vuelve a cargar la página."),
        ("Settlement with ID", "Ese pago ya no existe: alguien lo ha deshecho. Vuelve a cargar la página."),
        ("settles a group debt", "Este pago salda una deuda. Deshazlo desde su grupo."),
        ("The user has been deleted", "La sesión ya no es válida. Inicia sesión de nuevo.")
    ];

    public static string Translate(string? message)
        => Messages.FirstOrDefault(x => message?.Contains(x.Contains, StringComparison.OrdinalIgnoreCase) == true).Text
            ?? "No se ha podido guardar. Revisa los datos e inténtalo otra vez.";
}
