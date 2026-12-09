# Sistema de Gestión de Eventos del Campus (CEMS)

Proyecto 1 de COMP2052. CampusEvents es una aplicación web creada con ASP.NET Core MVC, .NET 10, Entity Framework Core y SQL Server.

[**Abrir CampusEvents en Azure**](https://cems-lesson10-web-hrhzeehweqbkaqhf.spaincentral-01.azurewebsites.net/Events)

## Funciones de la aplicación

- **Visitante** — Consulta, busca y filtra eventos publicados y abre sus detalles.
- **Participante** — Crea una cuenta, inicia sesión, se inscribe en eventos y cancela sus propias inscripciones.
- **Organizador** — Crea y administra sus eventos, publica borradores y consulta la lista de inscritos de sus eventos.
- **Administrador** — Gestiona categorías y permisos de organizador, supervisa eventos de distintos organizadores y puede cancelar eventos elegibles.

## Requisitos para ejecutar el proyecto localmente

- Windows con Git, el SDK de .NET 10 y SQL Server Express LocalDB.
- La herramienta `dotnet-ef` de la versión 10 para aplicar las migraciones.

## Clonar, compilar y probar

Ejecuta estos comandos en PowerShell.

```powershell
git clone https://github.com/angelx3800/CampusEventstr.git
cd CampusEventstr
sqllocaldb start MSSQLLocalDB
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx
dotnet test .\CampusEvents.slnx
```

## Ejecutar la aplicación en desarrollo

Configura la conexión local y las cuentas ficticias de desarrollo. Reemplaza `CONTRASENA_LOCAL_ADMIN` y `CONTRASENA_LOCAL_ORGANIZADOR` por dos contraseñas distintas que cumplan las reglas de la aplicación. Estas cuentas se usan solo en LocalDB.

```powershell
$proyecto = '.\CampusEvents\CampusEvents.csproj'

dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=CemsLocalDev;Trusted_Connection=True;TrustServerCertificate=True;' --project $proyecto
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@campus.local" --project $proyecto
dotnet user-secrets set "SeedAccounts:Administrator:Password" "CONTRASENA_LOCAL_ADMIN" --project $proyecto
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizador@campus.local" --project $proyecto
dotnet user-secrets set "SeedAccounts:Organizer:Password" "CONTRASENA_LOCAL_ORGANIZADOR" --project $proyecto

$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project $proyecto --startup-project $proyecto
dotnet dev-certs https --trust
dotnet run --project $proyecto --launch-profile https
```

Abre la dirección que imprime la terminal y selecciona **Events**.

## Despliegue en Azure

El entorno publicado usa Azure App Service y Azure SQL. Para preparar otro entorno, consulta el [procedimiento de operaciones](https://github.com/angelx3800/CampusEventstr/blob/main/docs/Operations-SOP.md). Allí se documenta la configuración del host y de la base de datos. Guarda la cadena de conexión con permisos limitados en App Service y configura el entorno como `Production`.

El repositorio incluye dos flujos de GitHub Actions.

1. **CEMS CI** restaura las dependencias, compila en modo Release, ejecuta las pruebas con LocalDB y genera el ZIP con su huella SHA-256.
2. **CEMS Azure Deploy** llama al flujo de CI cuando se integran cambios a `main`. Cuando pasan las pruebas, verifica la huella del ZIP, inicia sesión en Azure mediante OpenID Connect, despliega el paquete y comprueba que `/Events` responda por HTTPS.

Para habilitar el despliegue desde otro repositorio, configura la identidad federada con permiso sobre la aplicación web y registra `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` y `AZURE_SUBSCRIPTION_ID` en los secretos de GitHub Actions. Ajusta el nombre de la aplicación y su URL en el flujo de despliegue si usas otro host.

- [Flujo de integración continua](https://github.com/angelx3800/CampusEventstr/blob/main/.github/workflows/cems-ci.yml)
- [Flujo de despliegue](https://github.com/angelx3800/CampusEventstr/blob/main/.github/workflows/cems-deploy-azure.yml)
- [Evidencia del despliegue exitoso en Azure](https://github.com/angelx3800/CampusEventstr/actions/runs/48306674956)

## Documentación del proyecto

- [Matriz de trazabilidad de requisitos y evidencia de aceptación](https://github.com/angelx3800/CampusEventstr/blob/main/RTM.MD)
- [Evidencia de las lecciones 01 a 08](https://github.com/angelx3800/CampusEventstr/blob/main/docs/traceability.md)
- [Trazabilidad y evidencia de las lecciones 09 y 10](https://github.com/angelx3800/CampusEventstr/blob/main/docs/Project1-Traceability.md)
- [Preparación para producción](https://github.com/angelx3800/CampusEventstr/blob/main/docs/Production-Readiness.md)
- [Procedimiento de operaciones y despliegue](https://github.com/angelx3800/CampusEventstr/blob/main/docs/Operations-SOP.md)
- [Recuperación y respuesta a incidentes](https://github.com/angelx3800/CampusEventstr/blob/main/docs/Recovery-and-Incident-Response.md)
