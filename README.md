<div align="center">

<img src="cuentia.svg" alt="Logo de Cuentia" width="128">

# Cuentia

**Los gastos de cada uno y los de los dos, en un mismo sitio.**<br>
Web y API para llevar las cuentas personales y compartidas entre dos personas.

<p>
  <a href="https://dotnet.microsoft.com"><img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&labelColor=1e1e2e&logo=dotnet&logoColor=white"></a>
  <a href="https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor"><img alt="Blazor WebAssembly" src="https://img.shields.io/badge/Web-Blazor-512BD4?style=flat-square&labelColor=1e1e2e&logo=blazor&logoColor=white"></a>
  <a href="https://learn.microsoft.com/ef/core"><img alt="EF Core 10" src="https://img.shields.io/badge/EF_Core-10-512BD4?style=flat-square&labelColor=1e1e2e&logo=dotnet&logoColor=white"></a>
  <a href="https://www.microsoft.com/sql-server"><img alt="SQL Server" src="https://img.shields.io/badge/BD-SQL_Server-CC2927?style=flat-square&labelColor=1e1e2e"></a>
  <a href="https://jwt.io"><img alt="Autenticación con JWT" src="https://img.shields.io/badge/Auth-JWT-F9E2AF?style=flat-square&labelColor=1e1e2e"></a>
  <a href="#arrancar"><img alt="Documentación con Swagger" src="https://img.shields.io/badge/Docs-Swagger-85EA2D?style=flat-square&labelColor=1e1e2e&logo=swagger&logoColor=white"></a>
  <a href="LICENSE.txt"><img alt="Todos los derechos reservados" src="https://img.shields.io/badge/Licencia-Todos_los_derechos_reservados-94E2D5?style=flat-square&labelColor=1e1e2e"></a>
</p>

[Qué hace](#qué-hace) · [Arrancar](#arrancar) · [Permisos](#quién-puede-hacer-qué) · [Saldos](#cómo-se-calcula-el-saldo) · [Endpoints](#endpoints) · [Arquitectura](#arquitectura)

</div>

---

<div align="center">
  <img src="docs/movimientos.png" alt="Pantalla de movimientos: lo gastado en el mes, una barra por día y la lista" width="66%">
  <img src="docs/grupo.png" alt="Un grupo en el móvil: el logo como gráfica de lo que ha pagado cada persona" width="31%">
</div>

<div align="center">
  <img src="docs/previstos.png" alt="Pantalla de gastos previstos: lo que queda libre este mes y los próximos pagos" width="70%">
</div>

Hay un color para lo tuyo, otro para lo de la otra persona y otro para lo que compartís. La misma web se adapta al móvil.

<div align="center">
  <img src="docs/temas.png" alt="El selector de temas: Original, Verbena, Sandía, Piscina, Naranjada y Bosque" width="70%">
</div>

Hay seis temas para elegir, desde los tres círculos de la barra. Cada dispositivo recuerda el suyo.

## Qué hace

| | Función | Qué permite |
|:---:|---|---|
| 👤 | **Gastos personales** | Sin grupo, un gasto solo lo ve quien lo crea. |
| 👥 | **Grupos de dos** | Propietario e invitado ven los movimientos del grupo, pero no la cuenta del otro. |
| ➗ | **Reparto** | Cada gasto de grupo va a medias, por porcentaje o entero a cargo de la otra persona, y el grupo dice quién debe a quién. |
| 🤝 | **Saldar** | Un botón deja la deuda a cero, o en parte, y ajusta el saldo de los dos. |
| 💶 | **Saldo al día** | Gastos y transferencias ajustan el saldo al crearse, editarse y eliminarse. |
| 📅 | **Gastos previstos** | Apuntas lo que vas a pagar, una vez o cada semana, mes o año, y ves cuánto te queda libre. |
| 🔁 | **Transferencias** | Cada una indica si el dinero entra o sale. |
| 🌍 | **Varias monedas** | Cada cuenta tiene la suya y solo admite movimientos en ella. |
| 🗣️ | **Idiomas** | Español, catalán e inglés, en la web y en los mensajes de la API. La web empieza en el del navegador y cada dispositivo recuerda el que elijas. |

## Arrancar

| Hace falta | Para qué |
|---|---|
| SDK de .NET 10 | Compilar y ejecutar |
| SQL Server | Base de datos |
| `dotnet tool install --global dotnet-ef` | Aplicar las migraciones |

**1. Configurar los secretos.** Se guardan en tu equipo, nunca en el repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:SQL_SERVER_DB" "Server=localhost,1433;Database=CuentiaDEV;User Id=sa;Password=...;TrustServerCertificate=True" --project Cuentia.API
dotnet user-secrets set "JWT_SECRET" "$(openssl rand -base64 48)" --project Cuentia.API
```

**2. Crear la base de datos:**

```bash
dotnet ef database update -p Cuentia.Infrastructure -s Cuentia.API
```

**3. Arrancar la API y la web**, cada una en su terminal:

```bash
dotnet run --project Cuentia.API --launch-profile https
dotnet run --project Cuentia.Web --launch-profile https
```

| | Dirección |
|---|---|
| Web | `https://localhost:7053` |
| Swagger | `https://localhost:7212/swagger`. Inicia sesión y pega el token en **Authorize** |

La primera vez, ejecuta `dotnet dev-certs https --trust` para que el navegador acepte el certificado local. Si la API está en otra dirección, cámbiala en `Cuentia.Web/wwwroot/appsettings.json`.

<details>
<summary><b>Todas las claves de configuración</b></summary>

<br>

| Clave | Obligatoria | Para qué |
|---|:---:|---|
| `ConnectionStrings:SQL_SERVER_DB` | Sí | Base de datos |
| `JWT_SECRET` | Sí | Firma de los tokens, 32 bytes o más |
| `ADMIN_EMAIL` | No | Al arrancar, da el rol `Admin` a ese usuario |
| `ADMIN_PASSWORD` | No | Si `ADMIN_EMAIL` no está registrado, lo crea con esta contraseña y el nombre `admin`. No cambia la de un usuario que ya existe |

La contraseña necesita seis caracteres o más, con mayúscula, minúscula, número y signo.

</details>

## Quién puede hacer qué

| Recurso | Consultar | Crear | Modificar y eliminar |
|---|---|---|---|
| 🏦 Cuentas | Su dueño | Cualquiera, para sí mismo | Su dueño |
| 👤 Movimientos personales | Su autor | Cualquiera, con una cuenta propia | Su autor |
| 👥 Movimientos de un grupo | Los dos miembros | Los dos miembros | Su autor |
| 📅 Previstos personales | Su autor | Cualquiera, con una cuenta propia | Su autor |
| 📅 Previstos de un grupo | Los dos miembros | Los dos miembros | Su autor; pagarlos, los dos |
| 🤝 Pagos que saldan un grupo | Los dos miembros | Los dos miembros, con una cuenta propia | Los dos miembros pueden deshacerlos |
| 🏠 Grupos | Propietario e invitado | Cualquiera | Propietario |
| 🏷️ Categorías y métodos de pago | Todos | `Admin` | `Admin` (solo eliminar) |
| 🌍 Monedas | Todos | `Admin` | `Admin` (solo eliminar) |
| 🙋 Usuarios | Uno mismo o `Admin`; por email exacto, todos | Registro libre | Uno mismo; `Admin` puede eliminar |
| 🙋 Panel de administración | `Admin` | Categorías y métodos de pago | Dar/quitar `Admin`; eliminar usuarios, categorías y métodos de pago |

> [!IMPORTANT]
> El rol `Admin` mantiene los catálogos y los usuarios. **No da acceso a las cuentas ni a los movimientos de otras personas.**

## Cómo se calcula el saldo

```mermaid
flowchart LR
    G["Gasto"] -->|resta| S(["Saldo de la cuenta"])
    E["Transferencia que entra<br>direction: 1"] -->|suma| S
    O["Transferencia que sale<br>direction: 2"] -->|resta| S
```

- El movimiento y el saldo se guardan juntos: si algo falla, no se aplica ninguno.
- Si dos peticiones cambian el mismo movimiento a la vez, una recibe un error `409` y debe repetirse.
- El saldo puede quedar en negativo, como en una cuenta en descubierto.
- Un gasto previsto no toca el saldo. Al confirmar su pago se crea el gasto, a nombre de quien paga, y el previsto pasa a su siguiente fecha.
- Una compra en otra moneda se registra con el importe que cobró el banco. Cuentia no convierte divisas.
- La moneda de una cuenta solo se puede cambiar mientras no tenga movimientos ni gastos previstos.

## Cómo se calcula la deuda

- Cada gasto de grupo guarda en `partnerShare` lo que le toca a la otra persona. Si no se envía, es la mitad.
- A medias, si sobra un céntimo, lo asume quien paga.
- La deuda es la diferencia entre lo que le toca a cada uno de lo que pagó el otro, por separado en cada moneda.
- El reparto no toca el saldo: de la cuenta de quien paga se resta el gasto entero.
- Un previsto también guarda su reparto. Al pagarlo se aplica según quién paga y, si el importe cambia, en la misma proporción.

### Saldar

- Al apuntarlo se indica si se pagó en persona o a distancia. A distancia hay que adjuntar un comprobante; en persona es opcional.
- El comprobante es una imagen JPEG, PNG o WebP de hasta 5 MB, en `receipt` y en Base64. Lo ven los dos miembros y se borra al deshacer el pago.
- Lo apunta cualquiera de los dos con su propia cuenta y la deuda baja en ese momento. La otra persona confirma después la suya: nadie ve las cuentas del otro.
- Cada saldo cambia con una transferencia personal, al apuntar el pago o al confirmarlo. Cuentia no mueve dinero real.
- No se puede saldar más de lo que se debe. Si los dos lo apuntan a la vez, el segundo recibe un error.
- Esas transferencias no se corrigen por separado. Al deshacer el pago vuelven la deuda y los saldos de los dos.

## Endpoints

Todos necesitan un token, menos los de `/api/auth`. 🔑 indica que hace falta el rol `Admin`.

| Ruta | GET | POST | PATCH | DELETE |
|---|:---:|:---:|:---:|:---:|
| `/api/accounts` | ✅ | ✅ | ✅ | ✅ |
| `/api/expenses` | ✅ | ✅ | ✅ | ✅ |
| `/api/transfers` | ✅ | ✅ | ✅ | ✅ |
| `/api/planned-expenses` | ✅ | ✅ | ✅ | ✅ |
| `/api/expenses-groups` | ✅ | ✅ | ✅ | ✅ |
| `/api/categories` | ✅ | 🔑 | — | 🔑 |
| `/api/payment-methods` | ✅ | 🔑 | — | 🔑 |
| `/api/currencies` | ✅ | 🔑 | — | 🔑 |
| `/api/users` 🔑 | ✅ | 🔑 | — | — |
| `/api/users/{id}/admin` 🔑 | — | ✅ | 🔑 | — |

Cada recurso se consulta también con `/{id}` y con `/{id}/relations`, que incluye sus datos relacionados. Los gastos previstos no tienen `/relations`.

`POST /api/planned-expenses/{id}/pay` confirma un pago. En `dueDate` va la fecha prevista que se paga: si alguien la ha pagado antes, responde con un error en vez de cobrarla dos veces.

Los pagos que saldan un grupo se consultan con `/api/expenses-groups/{id}/relations`:

| Método | Ruta | Qué hace |
|---|---|---|
| `POST` | `/api/expenses-groups/{id}/settlements` | Apuntar un pago. En `payerID` va quien debe. Si `inPerson` es falso, `receipt` es obligatorio |
| `GET` | `/api/expenses-groups/{id}/settlements/{id}/receipt` | Ver el comprobante |
| `POST` | `/api/expenses-groups/{id}/settlements/{id}/confirm` | Confirmar, con tu cuenta, el que apuntó la otra persona |
| `DELETE` | `/api/expenses-groups/{id}/settlements/{id}` | Deshacerlo |

<details>
<summary><b>Autenticación y usuarios</b></summary>

<br>

| Método | Ruta | Qué hace |
|---|---|---|
| `POST` | `/api/auth/register` | Crear una cuenta de usuario |
| `POST` | `/api/auth/login` | Obtener el token, válido durante dos horas |
| `GET` | `/api/users/current` | Tus datos |
| `GET` | `/api/users/search?email=` | Buscar a alguien por su email exacto para invitarlo a un grupo |
| `GET` | `/api/users/{id}` | Datos de un usuario: uno mismo o `Admin` |
| `GET` | `/api/users/{id}/relations` | Tu usuario con sus cuentas y gastos |
| `DELETE` | `/api/users/{id}` | Eliminar un usuario sin datos asociados: uno mismo o `Admin` |
| `GET` `POST` | `/api/users` 🔑 | Listar y crear usuarios |
| `PUT` | `/api/users/{id}/admin` 🔑 | Dar el rol `Admin` |
| `DELETE` | `/api/users/{id}/admin` 🔑 | Quitar el rol `Admin` |

</details>

## Arquitectura

```mermaid
flowchart TD
    WEB["<b>Cuentia.Web</b><br>Blazor WebAssembly"] -->|HTTP| API
    WEB --> SHA["<b>Cuentia.Shared</b><br>DTOs y respuestas"]
    API["<b>Cuentia.API</b><br>Controladores, errores y arranque"] --> APP["<b>Cuentia.Application</b><br>Servicios y permisos"]
    APP --> INF["<b>Cuentia.Infrastructure</b><br>EF Core y migraciones"]
    INF --> DOM["<b>Cuentia.Domain</b><br>Modelos y excepciones"]
    APP --> SHA
    DOM --> SHA
    INF --> DB[("SQL Server")]
```

La web y la API usan las mismas clases de `Cuentia.Shared`: un cambio en un DTO se comprueba al compilar las dos.

Los textos también son comunes y están en `Cuentia.Shared/Resources`: `Texts.resx` (español), `Texts.en.resx` y `Texts.ca.resx`. La API elige el idioma por la cabecera `Accept-Language`; sin ella, responde en español.

<details>
<summary><b>Modelo de datos</b></summary>

<br>

```mermaid
erDiagram
    Users ||--o{ Accounts : tiene
    Users ||--o{ ExpensesGroups : "propietario o invitado"
    Users ||--o{ Expenses : registra
    Users ||--o{ Transfers : registra
    Users ||--o{ PlannedExpenses : prevé
    Currencies ||--o{ Accounts : "moneda del saldo"
    Accounts ||--o{ Expenses : paga
    Accounts ||--o{ Transfers : mueve
    ExpensesGroups |o--o{ Expenses : agrupa
    ExpensesGroups |o--o{ Transfers : agrupa
    Accounts ||--o{ PlannedExpenses : pagará
    ExpensesGroups |o--o{ PlannedExpenses : agrupa
    ExpensesGroups ||--o{ Settlements : salda
    Settlements |o--o{ Transfers : "una por persona"
    Settlements ||--o| SettlementReceipts : justifica
```

Categorías, métodos de pago y monedas se relacionan también con cada movimiento. Las tablas de Identity no aparecen.

</details>

---

<div align="center">

<img src="cuentia.svg" alt="" width="32">

**Cuentia** · Hecho por Unai con .NET · [Todos los derechos reservados](LICENSE.txt)

[Volver arriba](#cuentia)

</div>
