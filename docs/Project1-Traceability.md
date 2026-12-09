# Project 1 — CEMS traceability and acceptance evidence

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR LESSON SLICE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.

Place pending procedures in the verification/evidence field and enter their observed results after execution.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AC-010 | `tests/CampusEvents.Tests/` | El 2026-12-06, `dotnet test .\CampusEvents.slnx` reportó 84 pruebas aprobadas en Windows con .NET 10 y SQL Server Express LocalDB. | VERIFIED FOR LESSON SLICE | Suite local de regresión de la Lesson 09. |
| AC-012 | Azure App Service y GitHub Actions | El 9 de diciembre de 2026, [CEMS Azure Deploy #1](https://github.com/angelx3800/CampusEventstr/actions/runs/48306674956) pasó las pruebas, desplegó el commit 8976069 y verificó /Events. | PARTIAL | Consulta [RTM.MD](../RTM.MD) para las pruebas de aceptación. |

Consulta [traceability.md](traceability.md) para ver los registros fechados de las Lessons 01–08.


## Evidence context

Consulta el [contexto de la evidencia](../RTM.MD#contexto-de-la-evidencia).

## Revisión de consultas — Lesson 09

| Pantalla | Hallazgo de la revisión de código |
| --- | --- |
| Catálogo público | Filtra eventos publicados que aún no han comenzado, aplica la búsqueda y la categoría, y luego cuenta y pagina los resultados. Los enlaces conservan la búsqueda, la categoría y el tamaño de página. |
| Panel de administrador | Incluye todos los estados y organizadores. Consulta una página de 10, 25 o 50 eventos y conserva la página y el tamaño al regresar de una cancelación. |
| Detalles e inscripciones | Details calcula la disponibilidad desde las inscripciones guardadas. My Registrations filtra por el usuario conectado. La lista del organizador verifica el acceso al evento antes de consultar a sus participantes. |

**Evidencia:** Revisión del código heredado del commit `3d19af7`. - Control de publicación verificado: en el [PR temporal #2](https://github.com/angelx3800/CampusEventstr/pull/2/checks), 84 pruebas pasaron y solo falló `DeliberateFailureForCiCheck`. GitHub conservó el reporte TRX y omitió la publicación del ZIP.
- La evidencia del despliegue está en la lección 10 de [RTM.MD](../RTM.MD).
## Auditoría de dependencias — Lesson 09

- **Fecha y entorno** — 2026-12-06, Windows, SDK .NET `10.0.404`.
- **Alcance** — Dependencias directas y transitivas de `CampusEvents` y `CampusEvents.Tests`.
- **Fuentes consultadas** — NuGet.org y el origen local de paquetes del SDK.
- **Resultado** — NuGet reportó cero paquetes vulnerables en ambos proyectos con las fuentes consultadas.

Comandos ejecutados:

```powershell
dotnet package list --project .\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list --project .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --vulnerable --include-transitive
```

## Verificación de registros de seguridad — Lesson 09

**Entorno:** Windows, aplicación local y datos de prueba.

Se otorgó y retiró el rol Organizer a una cuenta de prueba. También se canceló un evento de prueba desde el panel de administrador.

La terminal mostró `OrganizerGrant`, `OrganizerRemoval` y `AdministratorEventCancellation` con resultado `Succeeded`. Los tres registros incluyeron identificadores y el ID de la solicitud. No mostraron nombres, correos, contraseñas ni cookies.

**Estado:** VERIFIED FOR LESSON SLICE para los tres registros revisados. Queda pendiente verificar las marcas de tiempo en UTC.
## GitHub Actions — Lesson 09

- Ejecución: [CEMS CI — PR #1](https://github.com/angelx3800/CampusEventstr/actions/runs/47694284600)
- Commit de compilación: `310e549f79d9e1e484c4a13d2b475a9d3a207178`
- AC-010: `CemsCi.trx` registró 84 pruebas ejecutadas, 84 aprobadas y 0 fallidas con SQL Server LocalDB.
- Paquete: GitHub Actions generó y subió `cems-release.zip`. El SHA-256 está en [Operations-SOP.md](Operations-SOP.md).
- El bloqueo de publicación se verificó en el [PR #2](https://github.com/angelx3800/CampusEventstr/pull/2/checks).

El 8 de diciembre de 2026 desplegué CampusEvents manualmente en Azure App Service. Verifiqué que el catálogo público mostrara «Feria de Tecnología CEMS» y que un participante pudiera inscribirse, cancelar y volver a inscribirse. La inscripción se conservó después de reiniciar la aplicación. Al cancelar quedaron 5 plazas disponibles y al volver a inscribirse quedaron 4.

El participante recibió Access denied al abrir /AdminUsers. El organizador pudo consultar los inscritos de su propio evento y recibió Event Not Found al intentar consultar los de un evento ajeno. El Administrador pudo ver los eventos en el panel de supervisión. La cuenta con ambos roles pudo consultar los inscritos de la feria. La cancelación administrativa se probó con un segundo evento, que conservó su organizador y quedó en estado Cancelled.