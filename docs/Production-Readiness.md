| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Account endpoints and HTTP tests | Pending limiter test | NOT VERIFIED | Choose limiter budget and lockout policy |
| OPS-HTTP-LOG | Application/host operator | HTTP logging middleware and restricted diagnostic sink | Pending metadata and redaction check | NOT VERIFIED | Approve fields, access and retention |
| OPS-SQL | Deployment operator / DBA | Runtime and migration identities | Pending privilege review | NOT VERIFIED | Confirm approved principal separation |
| OPS-RECOVERY | Backup operator | Isolated SQL recovery | Pending rehearsal | NOT VERIFIED | Confirm restore access and target |
## Inventario de configuración

| Configuración | Desarrollo | Responsable en producción | Qué verificar |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User Secrets y SQL Server Express LocalDB | Operador del alojamiento y DBA | Base de destino, conexión cifrada y permisos de la cuenta de ejecución. |
| `SeedAccounts:*` | User Secrets para las cuentas de prueba | Mantenedor de la aplicación | Las cuentas de prueba se preparan únicamente en Development. |
| `ASPNETCORE_ENVIRONMENT` | Perfil de ejecución local | Operador del alojamiento | El entorno publicado usa la página de error genérica prevista. |
|Zona horaria de la aplicación | `TimeProvider.GetLocalNow().DateTime` usa la zona local del host. Las pruebas existentes usan un reloj fijo UTC−04. | Mantenedor de la aplicación | **BLOCKED—POLICY UNDECIDED.** Pendiente confirmar la zona horaria oficial de CEMS y su política de horario de verano (DST). Con esa decisión se podrá configurar la zona y probar la elegibilidad justo antes, en el instante y después del inicio de un evento. |
| Cookie de Identity | Configuración de Identity en `Program.cs` | Mantenedor de la aplicación | Revisar HTTPS, HttpOnly, SameSite, expiración y renovación. |
| Claves de ASP.NET Core Data Protection | Almacenamiento del entorno de desarrollo | Operador del alojamiento | Definir almacenamiento protegido y persistente, permisos y respaldo. |
| Proxy, TLS, puertos y acceso a SQL Server | Configuración local | Operador de infraestructura | Verificar los proxies de confianza, el cifrado y el acceso restringido a SQL Server. |

**Estado del entorno publicado:** Pendiente de confirmar el host y sus controles.
## Matriz de permisos y responsabilidades

| Cuenta o autoridad | Responsabilidad en CEMS | Límite de sus permisos |
| --- | --- | --- |
| Cuenta SQL de la aplicación | Ejecutar las consultas y guardar los cambios que necesitan CampusEvents e Identity. | Permisos de lectura y escritura sobre los datos que usa la aplicación. |
| Cuenta SQL de migraciones | Aplicar las migraciones de EF Core revisadas para cada despliegue. | Permisos para los cambios de esquema autorizados durante el despliegue. |
| Administrador de SQL Server (DBA) | Administrar la instancia, crear cuentas SQL y coordinar respaldos y restauraciones. | Sus permisos administrativos se reservan para tareas de la instancia. |
| Responsable de identidad y seguridad | Aprobar la creación de cuentas privilegiadas y definir quién puede asignar o revocar roles. | Los permisos dentro de CEMS se asignan mediante sus roles de aplicación. |
| Responsable de datos y privacidad | Decidir quién accede a los datos de participantes y cuánto tiempo se conservan. | El acceso a los datos queda sujeto a la autorización correspondiente. |

**Verificación pendiente:** Cuando se confirme el host, el operador y el DBA deberán probar por separado la cuenta de ejecución y la cuenta de migraciones.
## Cookies, claves de sesión y red

| Control | Qué se debe definir o comprobar | Responsable |
| --- | --- | --- |
| Cookie de Identity | Usar HTTPS en producción, verificar `Secure` y `HttpOnly`, y definir `SameSite`, expiración y renovación. | Mantenedor de la aplicación y operador del alojamiento |
| Claves de Data Protection | Definir almacenamiento persistente y protegido, permisos de acceso, respaldo y rotación. Si hay varias instancias, comprobar que compartan las claves. | Operador del alojamiento |
| Proxy y TLS | Identificar los proxies de confianza y verificar HTTPS y HSTS en el host publicado. | Operador de infraestructura |
| Acceso a SQL Server | Restringir el acceso de red y verificar por separado los permisos de las cuentas de ejecución y migración. | Operador de infraestructura y DBA |

**Estado:** BLOCKED—HOST NOT SPECIFIED. El operador deberá confirmar estas decisiones y comprobar si una sesión sigue funcionando después de reiniciar la aplicación.
## Inventario de datos y retención — Lesson 09

| Datos | Para qué se usan | Quién puede verlos | Responsable | Retención o exposición pendiente |
| --- | --- | --- | --- | --- |
| `ApplicationUser.DisplayName` y `Email` | Identificar la cuenta y mostrar los datos necesarios en la lista de participantes. | Titular de la cuenta, organizador del evento y administrador autorizado. | Responsable institucional de privacidad. | Confirmar si se permiten exportaciones o capturas con datos de participantes y cuánto tiempo pueden conservarse. |
| Roles de Identity y estado de inicio de sesión | Controlar el acceso y administrar permisos. | Componentes de la aplicación y administradores autorizados. | Responsable de seguridad. | Definir quién puede consultar los cambios de rol y los registros de intentos fallidos, y por cuánto tiempo. |
| `Event.OrganizerId` | Comprobar quién puede administrar un evento. | Aplicación y personal autorizado para administrar eventos. | Responsable de gestión de eventos. | Definir si el identificador puede aparecer en diagnósticos o exportaciones. |
| Asociación usuario–evento y fecha en `Registration` | Mostrar las inscripciones propias, calcular cupos y consultar la lista del evento. | Participante para sus propias inscripciones y organizador para sus propios eventos. | Responsable institucional de privacidad. | Confirmar cuándo se deben eliminar las inscripciones después del evento. |
| Cambios de rol realizados por administradores | Registrar asignaciones y retiradas de permisos. | Administradores autorizados y revisores de incidentes. | Responsable de seguridad. | Definir quién revisa los cambios y cuánto se conservan los registros. |
| Respaldos SQL, diagnósticos exportados y evidencias de pruebas | Recuperar datos, diagnosticar fallas y documentar pruebas. | Operadores y revisores designados. | Operador del alojamiento y responsable de respaldos. | Confirmar ubicación, cifrado, acceso y plazo de eliminación de las copias. |
## Registros de seguridad — Lesson 09

La aplicación registra las asignaciones y retiros exitosos del rol Organizer y las cancelaciones de eventos realizadas por un administrador.

Cada registro incluye la acción, el ID del usuario que la realizó, el tipo y el ID del recurso afectado, el resultado y el ID de la solicitud. La fecha y hora del registro deben quedar en UTC. Queda pendiente verificarlo en la salida de logs.

Los registros de estas acciones excluyen nombres, correos, contraseñas, cookies y cadenas de conexión. El acceso a los registros y su plazo de retención quedan pendientes de aprobación.