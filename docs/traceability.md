# Evidencia del proyecto Campus Events

## Lesson 01 — SRS to MVC: First Vertical Slice

**Fecha:** 2026-12-01  
**Entorno:** Windows, .NET 10 y Chrome.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| SRS §3.1–3.2 | Aplicación MVC, CSS compartido y prueba de xUnit | La solución compiló y xUnit reportó 1 prueba aprobada y 0 fallidas. | PARTIAL |
| SRS §9.2 | `GET /Events` → controlador → vista Razor | Chrome mostró `200 OK` para `/Events` y la página presentó **Student Research Showcase**. | IMPLEMENTED—UNVERIFIED |


## Lesson 02 — Relational Data and the Public Event Catalog

**Fecha:** 2026-12-01  
**Entorno:** Windows, Chrome y SQL Server Express LocalDB (`MSSQLLocalDB`).

| Requisito | Implementación | Evidencia | Estado | Notas |
| --- | --- | --- | --- | --- |
| UC-001 | Catálogo `/Events` y página de detalles | El catálogo abrió y los enlaces llevaron a los detalles de ambos eventos. | PARTIAL | Quedan búsqueda, filtros, paginación y disponibilidad. |
| FR-SRH-001 / BR-EVT-005 | Filtro de eventos publicados y próximos en `EventsController.Index()` | La base tenía cinco eventos. El catálogo mostró solo los dos publicados y próximos. El registro de EF Core mostró el filtro `WHERE`. | VERIFIED | Verificado con los datos de ejemplo. |
| FR-SRH-002 | Orden por `StartDateTime` y luego por `Id` | El catálogo mostró Library Research Night antes de Career Networking Lunch. El registro SQL mostró ambas columnas en `ORDER BY`. | VERIFIED | La prueba automatizada también cubre el desempate por ID. |
| FR-SRH-003 | `Details.cshtml` y `EventNotFound.cshtml` | Ambos eventos publicados abrieron sus detalles. El borrador con ID `3` devolvió `404` en Chrome. La prueba automatizada cubrió el borrador y el ID inexistente. | VERIFIED | Verificado para el alcance de esta lección. |
| FR-SRH-004 | Campos de `Details.cshtml` | La página mostró la categoría, el organizador y la capacidad configurada. | PARTIAL | Falta calcular los cupos disponibles. |
| FR-SRH-008 | Consulta de Details limitada a eventos publicados | Pendiente probar el acceso directo a un evento cancelado que antes estuvo publicado. | DEFERRED | Se completa más adelante. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | Migración `InitialCemsCatalog` | La migración contiene las restricciones de fechas y capacidad y la clave foránea de categoría. Las tablas se vieron en SSMS. | IMPLEMENTED—UNVERIFIED | Falta documentar la inspección de esas restricciones en LocalDB. |
| BR-CAT-001 | Modelo `Category` | Pendiente comprobar la unicidad del nombre sin distinguir mayúsculas. | DEFERRED | Se completa más adelante. |
| BR-CAT-002 | Clave foránea de categoría con borrado restringido | La migración generada contiene `ReferentialAction.Restrict` para la categoría. | VERIFIED | Verificación de la migración por inspección. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | User Secrets, página 404 y estilos responsivos | Se abrió un evento con Tab y Enter. En vista móvil, las etiquetas de Details quedaron encima de sus valores. El borrador mostró la página 404 personalizada. | PARTIAL | Evidencia del entorno de desarrollo. |
| NFR-PER-001–002 | Consulta EF Core del catálogo | El registro mostró `INNER JOIN`, `WHERE` y `ORDER BY`. En el depurador se observaron dos eventos después de `ToListAsync()`. | PARTIAL | La consulta aún no pagina los resultados. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Migración, catálogo, pruebas y configuración | Compilación exitosa. xUnit: 2 aprobadas y 0 fallidas. Los dos eventos siguieron apareciendo una sola vez después de reiniciar la app. | PARTIAL | La evidencia cubre el alcance actual de la Lesson 02. |

## Lesson 03 — Search, Filtering, and Pagination

**Fecha:** 2026-12-03

**Entorno:** Windows, .NET 10 y SQL Server Express LocalDB.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| FR-SRH-005–007 | Búsqueda por título o lugar y filtro por categoría en `/Events` | En Chrome se verificaron la búsqueda por título y lugar, el filtro por categoría y una combinación sin coincidencias que devolvió HTTP 200. | VERIFIED |
| FR-SRH-009 | Paginación en SQL Server con tamaños de 10, 25 y 50 | `Last` conservó la búsqueda, la categoría y el tamaño de 25. La última página filtrada mostró `Showing 51–52 of 52 events.` Un tamaño inválido devolvió HTTP 400 con la página de error personalizada. | VERIFIED |

**Pruebas automatizadas:** `dotnet test .\CampusEvents.slnx` completó las 17 pruebas con 0 fallidas.

**Limpieza:** Se retiró el código temporal de `Program.cs` y SSMS confirmó que se borraron los 52 talleres de `CampusEventsPaginationPractice`.