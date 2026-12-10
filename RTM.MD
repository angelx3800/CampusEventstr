# Proyecto 1 — Trazabilidad y evidencia de aceptación de CEMS

## Leyenda de estados de los requisitos

- **PLANIFICADO** — El trabajo relacionado con el requisito está programado.
- **APLAZADO** — El trabajo se pospuso con aprobación explícita.
- **PARCIAL** — Solo se completó o se verificó parte del alcance requerido.
- **IMPLEMENTADO, PENDIENTE DE VERIFICACIÓN** — La implementación existe y aún queda por ejecutar la comprobación correspondiente.
- **VERIFICADO PARA EL ALCANCE DE LA LECCIÓN** — Se observó correctamente el comportamiento evaluado en esa lección.
- **FALLIDO** — La comprobación se ejecutó y el resultado fue distinto del esperado.

Anota los procedimientos pendientes en la columna de verificación y evidencia. Registra los resultados observados después de ejecutar cada prueba.

## Registro de requisitos y pruebas de aceptación

| Requisito o referencia | Implementación o artefacto | Verificación y evidencia | Estado | Notas |
| --- | --- | --- | --- | --- |
| AC-010 | `tests/CampusEvents.Tests/` | El 6 de diciembre de 2026, `dotnet test .\CampusEvents.slnx` reportó 84 pruebas aprobadas en Windows con .NET 10 y SQL Server Express LocalDB. | VERIFICADO PARA EL ALCANCE DE LA LECCIÓN | Suite local de regresión de la lección 09. |
| AC-012 | Azure App Service y GitHub Actions | El 9 de diciembre de 2026, [CEMS Azure Deploy #1](https://github.com/angelx3800/CampusEventstr/actions/runs/48306674956) terminó con éxito en `main` para el commit `8976069`. Pasaron las pruebas, el despliegue y la comprobación de `/Events`. | VERIFICADO PARA EL ALCANCE DE LA LECCIÓN | Se documentaron el despliegue en Azure y los flujos demostrados de UC-001 a UC-008. |

Consulta [traceability.md](docs/traceability.md) para ver los registros fechados de las lecciones 01 a 08.

## Evidencia por caso de uso

| Caso | Resultado observado o pendiente |
| --- | --- |
| UC-001 | El catálogo de Azure mostró la feria publicada y abrió su ficha. En Azure, el catálogo mostró 10 eventos en la primera página y 1 en la segunda. Los tamaños 25 y 50 mostraron los 11 en una sola página. |
| UC-002 | El participante creó una cuenta, cerró sesión, volvió a entrar y recibió Access denied en `/AdminUsers`. |
| UC-003 | Al inscribirse en la feria quedaron 4 de 5 plazas disponibles. |
| UC-004 | La inscripción se conservó tras reiniciar App Service. Al cancelarla quedaron 5 plazas. |
| UC-005 | En Azure, el organizador creó y publicó la feria. En un evento separado, editó la ubicación de un borrador y después lo eliminó. |
| UC-006 | El organizador vio los inscritos de su evento y recibió Event Not Found en un evento ajeno. La cuenta con ambos roles pudo consultar la feria ajena. |
| UC-007 | En Azure, el administrador otorgó y retiró el acceso de organizador a una cuenta de prueba. También creó, renombró y eliminó una categoría temporal. |
| UC-008 | El administrador canceló el segundo evento y se conservó su organizador. En Azure, la segunda página del panel administrativo mostró los eventos 11 y 12 de 12 con tamaño de página 10. |

## Contexto de la evidencia

- **Fechas** — 6, 8 y 9 de diciembre de 2026.
- **Entornos** — Windows con SQL Server Express LocalDB para la regresión local, GitHub Actions para la integración y el despliegue, y Azure App Service con Azure SQL para las pruebas en la aplicación publicada.
- **Datos de prueba** — Cuentas y eventos ficticios.
- **Resultados y referencias** — Se documentan en las secciones de cada lección.

## Revisión de consultas — Lección 09

| Pantalla | Hallazgo de la revisión del código |
| --- | --- |
| Catálogo público | Filtra los eventos publicados que aún no han comenzado, aplica la búsqueda y la categoría, y luego cuenta y pagina los resultados. Los enlaces conservan la búsqueda, la categoría y el tamaño de página. |
| Panel de administrador | Incluye todos los estados y organizadores. Consulta páginas de 10, 25 o 50 eventos y conserva la página y el tamaño al regresar de una cancelación. |
| Detalles e inscripciones | La vista de detalles calcula la disponibilidad a partir de las inscripciones guardadas. La página de inscripciones filtra los resultados por el usuario conectado. La lista del organizador verifica el acceso al evento antes de consultar a sus participantes. |

- **Evidencia** — Se revisó el código heredado del commit `3d19af7`.
- **Control de publicación** — En el [PR temporal #2](https://github.com/angelx3800/CampusEventstr/pull/2/checks), pasaron 84 pruebas y solo falló `DeliberateFailureForCiCheck`. GitHub conservó el reporte TRX y omitió la publicación del ZIP.

## Auditoría de dependencias — Lección 09

- **Fecha y entorno** — 6 de diciembre de 2026, Windows y SDK de .NET `10.0.404`.
- **Alcance** — Dependencias directas y transitivas de `CampusEvents` y `CampusEvents.Tests`.
- **Fuentes consultadas** — NuGet.org y el origen local de paquetes del SDK.
- **Resultado** — NuGet reportó cero paquetes vulnerables en ambos proyectos con las fuentes consultadas.

Se ejecutaron los siguientes comandos.

```powershell
dotnet package list --project .\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list --project .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --vulnerable --include-transitive
```

## Verificación de registros de seguridad — Lección 09

Las pruebas se realizaron en Windows con la aplicación local y datos ficticios. Se otorgó y retiró el rol de organizador a una cuenta de prueba. También se canceló un evento de prueba desde el panel de administrador.

La terminal mostró `OrganizerGrant`, `OrganizerRemoval` y `AdministratorEventCancellation` con el resultado `Succeeded`. Los tres registros incluyeron identificadores y el ID de la solicitud. Los nombres, correos, contraseñas y cookies quedaron fuera de los registros revisados.

**Estado** — Verificado para el alcance de la lección en los tres registros revisados. Queda pendiente verificar las marcas de tiempo en UTC.

## GitHub Actions — Lección 09

- **Ejecución** — [CEMS CI — PR #1](https://github.com/angelx3800/CampusEventstr/actions/runs/47694284600).
- **Commit de compilación** — `310e549f79d9e1e484c4a13d2b475a9d3a207178`.
- **AC-010** — `CemsCi.trx` registró 84 pruebas ejecutadas, 84 aprobadas y 0 fallidas con SQL Server LocalDB.
- **Paquete** — GitHub Actions generó y subió `cems-release.zip`. La huella SHA-256 está en [Operations-SOP.md](docs/Operations-SOP.md).

## Evidencia de despliegue — Lección 10

El 8 de diciembre de 2026 desplegué CampusEvents manualmente en Azure App Service. Verifiqué que el [catálogo público](https://cems-lesson10-web-hrhzeehweqbkaqhf.spaincentral-01.azurewebsites.net/Events) mostrara «Feria de Tecnología CEMS» y que un participante pudiera inscribirse, cancelar y volver a inscribirse. La inscripción se conservó después de reiniciar la aplicación. Al cancelar quedaron 5 plazas disponibles y al volver a inscribirse quedaron 4.

El participante recibió el mensaje `Access denied` al abrir `/AdminUsers`. El organizador pudo consultar la lista de inscritos de su propio evento y recibió `Event Not Found` al intentar consultar la de un evento ajeno. El administrador pudo ver los eventos en el panel de supervisión. La cuenta con los roles de organizador y administrador pudo consultar la lista de inscritos de la feria. Probé la cancelación administrativa con un segundo evento, que quedó en estado `Cancelled` y conservó su organizador original.

El 9 de diciembre de 2026, [CEMS Azure Deploy #1](https://github.com/angelx3800/CampusEventstr/actions/runs/48306674956) terminó con éxito en `main` para el commit `8976069`. La ejecución pasó las pruebas, desplegó la aplicación en Azure y comprobó que `/Events` respondiera correctamente.

### Verificación posterior al PR #5

- [CEMS Azure Deploy](https://github.com/angelx3800/CampusEventstr/actions/runs/48316638239) aprobó las pruebas de SQL Server y HTTP, verificó la huella del ZIP y publicó el commit `d464456` en Azure. El paso de comprobación del catálogo terminó correctamente.
- El catálogo público respondió por HTTPS y mostró la feria publicada con el indicador `Page 1 of 1`. Para comprobar la navegación entre páginas, se necesitan suficientes eventos ficticios publicados y futuros para superar el tamaño de página seleccionado. La paginación administrativa también se verificó con una captura de la segunda página.
- Tras reiniciar App Service y recargar Admin Events en la misma pestaña, el administrador siguió conectado. Kudu confirmó la presencia de archivos de claves en la ruta predeterminada después del reinicio. Se revisó el registro del host con los metadatos de las entradas de IIS. La inscripción conservada ya está documentada. El ensayo de restauración aislada se registra por separado en el [procedimiento de recuperación](docs/Recovery-and-Incident-Response.md).
- El 10 de diciembre de 2026, en Azure, la búsqueda de `Feria` mostró la feria y una búsqueda sin coincidencias la excluyó. Con tamaños de 10, 25 y 50, solicitar la página 2 devolvió `Page 1 of 1`. La ficha del evento abrió correctamente y el panel administrativo redirigió al inicio de sesión cuando se abrió sin sesión. Más tarde, se comprobó la navegación con 11 eventos publicados.
- Con 11 eventos publicados, el catálogo devolvió HTTP 200 en ambas páginas. Con tamaño 10, la primera mostró 10 eventos y la segunda mostró 1, sin repetir eventos. Con tamaños 25 y 50, los 11 aparecieron en una sola página.
- En `/Admin/Events?page=2&pageSize=10`, la captura del 10 de diciembre de 2026 mostró `Page 2 of 2` y `Showing 11–12 of 12 Events`.
- El 10 de diciembre de 2026, la secuencia de registros de aplicación se conectó en Azure y solo mostró el mensaje de bienvenida después de recargar `/Events`. Una solicitud independiente al catálogo devolvió HTTP 200. En esa ventana no se capturaron entradas de arranque ni de la solicitud.
- Kudu confirmó que existían archivos `key-*.xml` en `%HOME%\ASP.NET\DataProtection-Keys`. La comprobación se limitó a la presencia de archivos y no mostró su contenido. La prueba de sesión ya había confirmado que el panel administrativo siguió accesible tras reiniciar.
- En `eventlog.xml`, Kudu mostró las entradas 1033 y 1032 de `IIS AspNetCore Module V2`, ambas de nivel 4 (informativo), a las 16:29:50 y 16:30:04 UTC del 10 de diciembre de 2026, respectivamente. Las diez entradas revisadas fueron informativas. La revisión se limitó a la fecha, el proveedor, el identificador y el nivel de cada entrada.

### Cierre de las pruebas funcionales en Azure

El 10 de diciembre de 2026, el operador confirmó la edición y eliminación de un borrador, el otorgamiento y retiro del rol de organizador, y la creación, edición y eliminación de una categoría temporal. Estos resultados completan la evidencia funcional registrada para los ocho casos de uso en el entorno desplegado.
