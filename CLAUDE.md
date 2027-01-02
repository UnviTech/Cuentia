# CLAUDE.md

Pautas para los agentes que trabajan en Cuentia, una web y una API en .NET 10 para llevar gastos personales y compartidos en grupos de dos o más personas. El [README](README.md) explica qué hace, cómo se arranca, los permisos y los endpoints: consúltalo antes de cambiar el comportamiento.

## Idioma

- Responde siempre en español.
- En español: comentarios, documentación XML, commits y README.
- En español, catalán e inglés: todo el texto que ve el usuario. Va en `Cuentia.Shared/Resources`, con la misma clave en los tres `Texts*.resx`, y se usa con `Texts.Clave`.
- En inglés: clases, métodos, variables, rutas, tablas, mensajes de excepción y logs.
- En la web, las clases CSS, las variables CSS y el JavaScript van en español (`formulario`, `--fondo`, `window.hoja`).

## Forma de trabajar

- Lee el código cercano antes de escribir y sigue su estilo. `Expense` es un buen ejemplo de recurso completo.
- Haz solo lo que se pide. Si ves otro problema, menciónalo en vez de arreglarlo de paso.
- Prefiere la solución más sencilla. No añadas paquetes, capas ni abstracciones sin una necesidad clara; si hace falta un paquete, pregunta antes.
- Si una petición es ambigua y afecta a los datos, los permisos o el saldo, pregunta.
- Si la tarea tiene un plan (`PLAN.md`), cúmplelo entero. Si te apartas de él o dejas algo sin hacer, dilo.
- No dejes métodos vacíos ni botones que no hacen nada.
- Al terminar, di qué has comprobado y qué no.

## Comandos

```bash
dotnet build Cuentia.slnx
dotnet run --project Cuentia.API --launch-profile https
dotnet run --project Cuentia.Web --launch-profile https
dotnet ef migrations add <Nombre> -p Cuentia.Infrastructure -s Cuentia.API
```

- La solución compila sin avisos: déjala igual.
- No hay proyecto de tests. Comprueba los cambios de la API en Swagger y los de la web en el navegador, también a tamaño de móvil.
- Si cambias el constructor de un servicio o su registro, arranca la API: las dependencias circulares no se ven al compilar.
- No ejecutes `dotnet format` sobre toda la solución: hoy cambiaría archivos ajenos a tu tarea.

## Arquitectura

| Proyecto | Contiene | Depende de |
|---|---|---|
| `Cuentia.Shared` | DTOs, enums y respuestas | — |
| `Cuentia.Domain` | Modelos, excepciones y constantes | Shared |
| `Cuentia.Infrastructure` | `CuentiaDbContext`, configuraciones y migraciones | Domain |
| `Cuentia.Application` | Servicios, interfaces, permisos y perfiles de AutoMapper | Domain, Infrastructure, Shared |
| `Cuentia.API` | Controladores, middleware y arranque | Application, Domain, Infrastructure |
| `Cuentia.Web` | Blazor WebAssembly | Solo Shared |

- Los controladores solo reciben la petición y llaman al servicio. Las reglas y los permisos van en `Application`.
- Los servicios usan `CuentiaDbContext` directamente: no hay repositorios.
- La API recibe y devuelve DTOs, nunca modelos.

**Al añadir un recurso:** modelo, configuración de EF, `DbSet`, migración, DTOs, perfil de AutoMapper, interfaz, servicio y controlador. El servicio se registra a mano en `Program.cs`; la configuración y el perfil se detectan solos.

**Clases base:** úsalas antes de repetir código.

| Base | Para qué |
|---|---|
| `ICuentiaService` | Operaciones comunes de los servicios, con o sin `GetOneWithRelations` |
| `CuentiaController` | Endpoints comunes; ya lleva `[ApiController]` y `[Authorize]` |
| `CatalogController`, `CatalogService` y `CatalogModel` | Catálogos: todos los consultan y solo `Admin` crea y elimina |
| `CuentiaProfile` | Conversiones entre el modelo y sus DTOs |
| `ReadDtoBase`, `Movement*Dto` y `SharedExpense*Dto` | Campos comunes de los DTOs; los últimos añaden el reparto |

Los permisos, los filtros y el saldo de cada recurso van en su servicio, no en una clase base.

## Reglas que no se pueden romper

### Saldo

- Los importes son `decimal`, con precisión `(18, 2)` en la base de datos. Nunca `double` ni `float`.
- Redondea con `BalanceService.RoundToCents` antes de guardar un movimiento.
- Todo movimiento ajusta el saldo con `IBalanceService`, en la misma transacción en que se guarda. Aparte de eso, el saldo solo cambia si su dueño edita la cuenta.
- Un movimiento usa la moneda de su cuenta. Cuentia no convierte divisas.
- `Amount` y `AccountID` son tokens de concurrencia en los movimientos: no los quites.

### Permisos y privacidad

- El usuario sale de `ICurrentUserService`, nunca del cuerpo de la petición.
- Filtra los listados por usuario y comprueba el acceso en cada lectura, edición y borrado. En los movimientos, usa `IMovementValidator`.
- En un grupo, cada miembro ve los movimientos de los demás, pero no sus cuentas: ni IBAN ni saldo. Revísalo en cada endpoint `/relations`.
- `Admin` no da acceso a las cuentas ni a los movimientos de otras personas.
- El rol y la existencia del usuario se comprueban en la base de datos, no solo en el token, que dura dos horas. En `OnTokenValidated`, lee los claims de `context.Principal`: el token ya no es un `JwtSecurityToken`, y convertirlo da `null` sin avisar.
- Ningún administrador puede quitarse el rol ni eliminar su cuenta mientras lo tenga. Compruébalo en el servicio: ocultar el botón no basta.
- Al eliminar un usuario, su fila solo se borra si ningún grupo depende de sus datos. Si no, se anonimiza y queda con `User.IsDeleted`: tenlo en cuenta al buscar usuarios y muestra `Texts.DeletedUser` como nombre.
- El borrado de usuarios y grupos va en `RemovalService`, que solo depende de `CuentiaDbContext`. No le añadas otros servicios ni lo repartas entre ellos: se crearía una dependencia circular.
- Todos los controladores llevan `[Authorize]`, salvo el de autenticación. Para restringir a administradores, usa `AppRoles.Admin`.

### Secretos

- Van en user secrets, nunca en `appsettings.json`, el código, los logs ni los commits.
- Todo lo que hay en `Cuentia.Web/wwwroot` es público.

## Código C#

- Respeta los tipos anulables. No calles un aviso con `!` sin saber por qué el valor no puede ser nulo.
- Usa `async`/`await` hasta el final: nada de `.Result` ni `.Wait()`. Los métodos de servicios y controladores no llevan el sufijo `Async`.
- Las propiedades de identificador se escriben `ID`, no `Id`: `UserID`, `CurrencyID`.
- En modelos y servicios, agrupa con las `#region` que ya se usan (`Properties`, `Related Properties`, `Fields & Dependencies`, `Constructors`, `Public Methods`...).
- Los comentarios explican el porqué, no repiten el código.
- Lanza `BadRequestException`, `ForbiddenException` o `NotFoundException`, con el mensaje en inglés para el log y el texto de `Texts` para el usuario, y deja que `CatchExceptionMiddleware` responda. No expongas detalles internos al cliente.
- Las fechas de auditoría van en UTC. `UpdatedAt` lo rellena `CuentiaDbContext`, salvo con `ExecuteUpdateAsync`, donde hay que ponerlo a mano.
- En consultas de solo lectura, usa `AsNoTracking()`.
- En un `PATCH`, los campos del DTO son anulables y los que no se envían conservan su valor.

## Base de datos

- Cada tabla se configura en su clase de `Configurations`: longitudes, precisión, índices y relaciones.
- Declara las relaciones de forma explícita con `DeleteBehavior.Restrict`. Sin ello, EF puede borrar movimientos en cascada.
- La longitud máxima debe coincidir en la configuración de EF, el DTO y el `maxlength` del formulario.
- No edites ni borres una migración que ya está en el repositorio: crea otra. Revisa el código generado, sobre todo si puede perder datos.
- Los datos iniciales (`HasData`) usan fechas fijas, no `DateTime.UtcNow`.
- No ejecutes `dotnet ef database update` ni `database drop` sin permiso.

## Web

- La lógica va en el code-behind (`.razor.cs`) y el marcado en `.razor`.
- Llama a la API con `ApiClient` y muestra `ex.Message` de `ApiException` tal cual: ya viene traducido. Los datos comunes a varias pantallas están en `Store`.
- Lo que se ve antes de que cargue la app está en `idioma.js`, no en `Texts`.
- `Get`, `Post` y `Patch` de `ApiClient` esperan JSON. Si el endpoint responde sin contenido, usa un método que no lea el cuerpo, como hacen `Put` y `Delete`.
- Lo que elimina datos pide confirmación con `ConfirmDelete`.
- Una página solo para administradores muestra «no encontrada» a los demás y no pide datos.
- Formatea importes, fechas y nombres de catálogos con `Labels`.
- Los textos son breves, tutean y dicen qué hacer cuando algo falla.

### Diseño

- Antes de maquetar, abre `app.css` y una página parecida, como `Accounts.razor`. La pantalla nueva debe parecer parte de la misma web.
- Reutiliza lo que hay: `.pagina` y `.cabecera` para la estructura, `.panel` para agrupar, `.campo` para los campos, `.boton`, `.pagar` y `.enlace` para las acciones, `.ficha` con `Icon` para las filas y `.oculto` para el texto de lectores de pantalla.
- Comprueba que cada clase que usas existe en `app.css`. No des por hecho las de otros proyectos, como `visually-hidden`.
- No redefinas una clase global (`.nota`, `.boton`, `.panel`...) para una sola página: limita el cambio con la clase de esa página.
- Alinea las filas con `grid` y deja los botones en columna aunque cambie su texto. Usa los mismos márgenes, huecos y radios que las páginas existentes.
- Usa las variables de color de `temas.css`, no colores fijos. `--tuyo`, `--suyo` y `--comun` tienen un significado: no los uses como decoración.
- Mira el resultado en el navegador, no solo el código: escritorio y móvil, un tema claro y otro oscuro (Verbena), y con nombres y correos largos. Si no puedes verlo, dilo.
- Mantén la accesibilidad: etiquetas en los campos, foco visible, uso con teclado y `prefers-reduced-motion`.

## Git

- No hagas commit ni push si no te lo piden.
- Mensajes `tipo: descripción`, en español y en minúscula, con `feat`, `fix`, `refactor`, `docs` o `chore`. Si hace falta, explica el porqué en el cuerpo.
- Un commit por cambio, y que compile.
- No reescribas el historial publicado ni fuerces un push.

## Antes de terminar

- [ ] La solución compila sin avisos.
- [ ] Has probado cada botón y cada endpoint nuevos, también sin permisos y con errores, o has dicho qué queda por probar.
- [ ] Si cambia la interfaz, la has visto en escritorio y móvil.
- [ ] Si cambia el modelo, hay una migración.
- [ ] Si cambian endpoints, permisos, configuración o funciones, el README está al día.
- [ ] No hay secretos ni cambios ajenos a la tarea.
