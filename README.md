# Cuentia

API para controlar gastos personales y compartidos entre dos personas. .NET 10, EF Core y SQL Server.

## Configuración

| Clave | Obligatoria | Para qué |
|---|:---:|---|
| `ConnectionStrings:SQL_SERVER_DB` | Sí | Base de datos |
| `JWT_SECRET` | Sí | Firma de los tokens, 32 bytes o más |
| `ADMIN_EMAIL` | No | Al arrancar, da el rol `Admin` a ese usuario si ya está registrado |

En desarrollo se guardan en los user secrets, nunca en el repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:SQL_SERVER_DB" "Server=localhost,1433;Database=CuentiaDEV;User Id=sa;Password=...;TrustServerCertificate=True" --project Cuentia.API
dotnet user-secrets set "JWT_SECRET" "$(openssl rand -base64 48)" --project Cuentia.API
```

## Arrancar

```bash
dotnet ef database update -p Cuentia.Infrastructure -s Cuentia.API
dotnet run --project Cuentia.API --launch-profile http
```

Swagger: `http://localhost:5272/swagger`. El token de `POST /api/auth/login` se indica en **Authorize**.

## Quién puede hacer qué

| Recurso | Consultar | Crear | Modificar y eliminar |
|---|---|---|---|
| Cuentas | Su dueño | Cualquiera, para sí mismo | Su dueño |
| Gastos y transferencias personales (sin grupo) | Su autor | Cualquiera, con una cuenta propia | Su autor |
| Gastos y transferencias de un grupo | Los dos miembros, sin ver la cuenta del otro | Los dos miembros | Su autor |
| Grupos | Propietario e invitado | Cualquiera | Propietario |
| Categorías y métodos de pago | Todos | Todos | `Admin` (solo eliminar) |
| Monedas, idiomas y recursos de idioma | Todos | `Admin` | `Admin` (solo eliminar) |
| Usuarios | Uno mismo o `Admin`; por email exacto, todos | Registro libre | Uno mismo; `Admin` puede eliminar |

Un gasto descuenta su importe del saldo de la cuenta. Una transferencia lo suma si entra (`"direction": 1`) o lo resta si sale (`"direction": 2`). Al editar o eliminar cualquiera de los dos, el saldo se corrige.

Cada cuenta tiene una moneda y solo admite movimientos en ella. Una compra en otra moneda se registra con el importe que cobró el banco. La moneda de una cuenta solo se puede cambiar mientras no tenga movimientos.

El rol `Admin` no da acceso a las cuentas ni a los movimientos de otras personas.
