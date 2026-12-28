# Panel de administración de usuarios

**Objetivo:** una página `/admin`, solo para el rol `Admin`, para ver y buscar usuarios, dar o quitar el rol y eliminar cuentas. La API ya sabe listar, crear y eliminar; falta gestionar el rol y toda la interfaz. No hace falta migración.

## 1. API

- `Cuentia.Shared`: nuevo `UserWithRoleReadDto : UserReadDto` con `IsAdmin`. Lo devuelven solo `GET /api/users` y `GET /api/users/current`. No va en `UserReadDto`, porque la búsqueda por email revelaría a cualquiera quién es administrador.
- `UserService.GetAll` y `GetCurrentUser`: leen el rol de la base de datos, con una sola consulta para todo el listado.
- `PUT` y `DELETE /api/users/{id}/admin`, con `[Authorize(Roles = AppRoles.Admin)]`: dan y quitan el rol. Repetir la llamada no da error. Cada cambio queda en el log con quién lo hizo y a quién.
- Nadie puede quitarse su propio rol, y un administrador no puede eliminar su cuenta mientras lo sea. Así no se queda el sistema sin administradores por error.
- `Program.cs`, en `OnTokenValidated`: el rol se lee de la base de datos en cada petición y se rechaza el token de un usuario eliminado. Hoy el rol va en el token, así que quitarlo tardaría hasta dos horas en surtir efecto. Cuesta una consulta más por petición.

## 2. Web

- `Session.User` y `Store.Load` pasan al nuevo DTO, con `IsAdmin`.
- `MainLayout`: enlace «Administración» en el menú de la cuenta, solo si `IsAdmin`. No va en la barra inferior, que en el móvil ya está llena. Necesita un icono y estilo para enlaces en `.menu-cuenta`.
- `Pages/Admin.razor` y su `.razor.cs`, con la ruta `/admin` en inglés y los textos en español: lista con nombre, correo, fecha de alta y distintivo de administrador, más un filtro por nombre o correo. Quien no sea administrador ve la página de «no encontrado» y no se piden datos.
- Acciones por usuario: «Hacer administrador», «Quitar administrador» y «Eliminar», todas con confirmación en dos pasos. `ConfirmDelete` recibe un texto de botón configurable. En tu propia fila no aparecen.
- `ErrorText`: mensajes nuevos, incluido el de un usuario con datos. La API no permite eliminarlo y el administrador no puede borrar esos datos por él.

## 3. Comprobación y documentación

- En Swagger: sin token `401`, usuario normal `403`, administrador correcto; quitarse el rol, eliminarse y eliminar a alguien con datos dan `400`.
- Con dos sesiones: al quitar el rol, la otra pierde el acceso en su siguiente petición.
- En el navegador: escritorio y móvil, tema claro y Verbena, y uso con teclado.
- README: permisos, endpoints y panel. La solución compila sin avisos.

**Commits:** API, web y README, por separado.

## Por decidir

- **Crear usuarios desde el panel:** propongo dejarlo fuera. El registro es libre y no se puede cambiar la contraseña, así que el administrador conocería para siempre la que ponga.
- **`ADMIN_EMAIL`:** ese usuario recupera el rol en cada arranque aunque se le quite en el panel. Propongo mantenerlo como vía de recuperación y explicarlo en el README.
- **Rutas que ya existen:** `/cuentas`, `/grupos`, `/previstos` y `/entrar`, entre otras, siguen en español. Propongo no tocarlas aquí; si las quieres en inglés, iría en un commit aparte.
