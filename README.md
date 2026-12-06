# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET 10.x SDK

## Run from the solution folder

```cmd
dotnet build
dotnet test
dotnet run --project ./CampusEvents
```

If you want to use HTTPS run:

```cmd
dotnet dev-certs https --trust
```

once, from then on only this:

```cmd
dotnet run --project ./CampusEvents --launch-profile https
```

If dependency restore reports a vulnerability, inspect the package advisory. Update the affected direct dependency to a compatible patched version, then rebuild and retest.

```cmd
dotnet package update --vulnerable --project ./CampusEvents
```

Open the URL printed by the application and select Events.

## Current scope

The application serves Home, Privacy, and Events pages through MVC, with shared navigation, project-owned CSS, and a controller-provided event title. It also includes an xUnit test project.
## Documentación del proyecto

- [Evidencia de las Lessons 01–08](docs/traceability.md)
- [Trazabilidad y evidencia de la Lesson 09](docs/Project1-Traceability.md)
- [Preparación para producción](docs/Production-Readiness.md)
- [Procedimiento de despliegue](docs/Operations-SOP.md)
- [Recuperación y respuesta a incidentes](docs/Recovery-and-Incident-Response.md)