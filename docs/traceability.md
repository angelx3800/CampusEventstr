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

## Lesson 04 — Identity, Authentication, Roles, and Protected Access

**Fecha:** 2026-12-03

**Entorno:** Windows, .NET 10, Chrome y SQL Server Express LocalDB.

| Requisito | Implementación | Evidencia observada |
| --- | --- | --- |
| UC-002, FR-ACC-001–002 | Registro con ASP.NET Core Identity | Se creó una cuenta de prueba. El formulario rechazó un correo duplicado y contraseñas que no coincidían. |
| FR-ACC-003–004 | Inicio de sesión | Las credenciales válidas permitieron entrar. Un correo desconocido y una contraseña incorrecta mostraron `Invalid login attempt.` |
| FR-ACC-005, NFR-SEC-003 | Logout por POST con token antifalsificación | Después de cerrar sesión, `/Participant` redirigió a Login. La suite HTTP cubrió el rechazo del POST sin token. |
| FR-ACC-006–007, BR-AUT-001, BR-AUT-004 | Área de participantes y regreso tras Login | El acceso anónimo a `/Participant` redirigió a Login. Después de iniciar sesión, la cuenta normal volvió a Participant Area. La página Access denied devolvió HTTP 403. |
| NFR-SEC-001–002 | Migración de Identity y asignación de roles | `AddIdentityAuthentication` quedó aplicada en `CampusEventsDb`. SSMS confirmó que `seed-organizer-001` conservó su ID y recibió el rol Organizer. La cuenta de administración recibió el rol Administrator. |
| NFR-SEC-004–005 | User Secrets y manejo de errores | Las cuentas de desarrollo se configuraron con User Secrets. Los errores de inicio de sesión mostraron un mensaje genérico. |
| AC-002, AC-010 | Pruebas de cuentas y regresión del catálogo | Pasaron 25 pruebas. El catálogo y los detalles de eventos publicados abrieron con y sin sesión. |

**Conflicto de correo:** En `CampusEventsIdentityConflictPractice`, la app se detuvo con `Administrator identity conflicts with an existing account.` La consulta en SSMS mostró `Rol = NULL` para `legacy-conflict-test`.

**Pruebas:** `dotnet test .\CampusEvents.slnx` — 25 aprobadas, 0 fallidas.

**Rama:** `lesson-04`. Referencia del commit pendiente.

## Lesson 05 — Organizer Event Forms, Validation, and Ownership

**Fecha:** 2026-12-04

**Entorno:** Windows, .NET 10 y SQL Server Express LocalDB.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| UC-005 / FR-EVT-001–003 | `Create`, `EventInputModel` y `Create.cshtml` | Se guardó un evento como Draft desde el navegador. La prueba HTTP confirmó que el servidor asigna el organizador autenticado y el estado Draft. | PARTIAL |
| FR-EVT-005 / BR-AUT-002 | `Manage` y `Manage.cshtml` | Las pruebas HTTP confirmaron que el acceso exige el rol Organizer y que la lista muestra solo sus eventos. | VERIFIED |
| FR-EVT-004 / BR-EVT-001 / BR-EVT-003–004 | Validación de Create y Edit | En el navegador, una hora de fin anterior a la de inicio mostró un error y el borrador conservó las horas guardadas. Las pruebas también cubrieron títulos inválidos, capacidad cero y categoría inexistente. | PARTIAL |
| FR-EVT-006 / BR-AUT-004 | Edit GET y POST con comprobación de propietario y estado Draft | Se actualizó el título de un borrador propio. Las pruebas confirmaron que se rechaza la edición de borradores ajenos y de eventos publicados o cancelados. | PARTIAL |
| NFR-SEC-003 / NFR-REL-001–002 | Antiforgery, validación y guardado de Create/Edit | Las pruebas confirmaron que los cambios válidos se guardan y que los rechazados conservan los datos. Queda por confirmar el rechazo de un POST sin token. | IMPLEMENTED—UNVERIFIED |
| NFR-USA-002 / NFR-ACC-001–003 / NFR-COM-002 | Vistas de Organizer y estilos compartidos | El formulario mostró el error de fechas y conservó los campos. Queda por revisar el foco con teclado y el diseño en pantalla estrecha. | IMPLEMENTED—UNVERIFIED |
| FR-SRH-009 / FR-ACC-001–007 / AC-010 | Catálogo, Identity y suite completa | La suite completa pasó con 36 pruebas aprobadas, incluidas las del catálogo y la autenticación. | PARTIAL || NFR-USA-002 / NFR-ACC-001–003 / NFR-COM-002 | Vistas de Organizer y estilos compartidos | El formulario conservó los datos al mostrar el error de fechas. En Create Event se verificó el foco visible con Tab y que los campos y botones se acomodan en vista móvil. | PARTIAL |

**Pruebas automatizadas:** `dotnet test .\CampusEvents.slnx` completó 36 pruebas aprobadas y 0 fallidas, incluidas las 11 nuevas de Organizer.

## Lesson 06 — Event Lifecycle, Business Rules, and Protected Mutations

**Fecha:** 2026-12-04

**Entorno:** Windows, .NET 10 y SQL Server Express LocalDB.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| UC-005 / FR-EVT-007 / BR-EVT-002 | `Publish` y formulario de Manage | Un borrador propio con inicio futuro pasó a Published. Las pruebas rechazaron estados inválidos, inicio igual o anterior a la hora actual y eventos ajenos. | VERIFIED FOR LESSON SLICE |
| FR-EVT-008 / BR-EVT-005 / FR-SRH-001–002 / FR-SRH-009 | Catálogo público con búsqueda, categoría y paginación | La prueba con búsqueda, categoría y tamaño de página 25 mostró el evento después de publicarlo y lo excluyó después de cancelarlo. Pasaron las pruebas de paginación existentes. | VERIFIED FOR LESSON SLICE |
| FR-EVT-009 / BR-EVT-006 | `Cancel` y formulario de Manage | Un evento publicado con inicio futuro pasó a Cancelled. Los intentos con estado, hora o propietario inválidos conservaron el registro. | VERIFIED FOR LESSON SLICE |
| FR-EVT-010 / FR-SRH-008 / BR-EVT-007 | Estado Cancelled y vista Details | El enlace directo devolvió HTTP 200 con aviso de cancelación. El evento quedó fuera del catálogo y la prueba de republicación confirmó el rechazo. | VERIFIED FOR LESSON SLICE |
| FR-EVT-011 / BR-EVT-008 | Confirmación de borrado y `DeleteConfirmed` | Abrir la confirmación conservó el borrador. El POST eliminó el borrador propio y preservó los eventos publicados, cancelados y ajenos. Queda pendiente verificar el conteo de registros activos. | PARTIAL |
| FR-EVT-004 / FR-EVT-006 / BR-EVT-009–010 | Edit GET y POST para Draft y Published | Una edición válida conservó propietario, estado y fecha de creación. La categoría inválida y la edición de un evento cancelado dejaron los datos intactos. Queda pendiente validar la capacidad frente a las inscripciones activas. | PARTIAL |
| FR-EVT-005 / FR-ACC-006 / BR-AUT-001–002 / BR-AUT-004 | Manage y acciones protegidas por rol y propietario | Las pruebas HTTP verificaron las restricciones de los endpoints de Organizer. | PARTIAL |
| NFR-SEC-001 / NFR-SEC-003 | Autenticación, autorización y antiforgery | Las pruebas verificaron la redirección de visitantes anónimos y usuarios sin rol Organizer, el rechazo de solicitudes sin token y la protección de eventos ajenos. | VERIFIED FOR LESSON SLICE |
| NFR-USA-003–004 / NFR-ACC-001–003 | Confirmación, avisos y controles de Manage y Delete | Se comprobó que Keep Event conserva el borrador. Queda por revisar el foco visible, el orden de navegación por teclado y la vista móvil. | IMPLEMENTED—UNVERIFIED |
| NFR-REL-001–002 / AC-003 / AC-005 / AC-009–010 | Validación de acciones y pruebas de persistencia | Pasaron las 56 pruebas. Las comprobaciones de base de datos verificaron los cambios autorizados y que los intentos rechazados conservaron los registros. | PARTIAL || NFR-USA-003–004 / NFR-ACC-001–003 | Confirmación, avisos y controles de Manage y Delete | Se verificó el foco visible con Tab y la activación de Delete Draft y Keep Event con Enter. El borrador siguió en la lista. En vista móvil, el aviso y los botones se leyeron completos sin desplazamiento horizontal. | VERIFIED FOR LESSON SLICE |

**Pruebas automatizadas:** `dotnet test .\CampusEvents.slnx` completó 56 pruebas aprobadas y 0 fallidas.

## Lesson 07 — Participant Registration, Capacity, and Reliability

**Fecha:** 2026-12-05

**Entorno:** Windows, .NET 10, SQL Server Express LocalDB y Chrome.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| UC-003 / FR-REG-001–005 / BR-REG-001–004 | `RegistrationService`, Register POST e índice único por usuario y evento | Se completaron dos inscripciones. Al ocuparse el último cupo, una cuenta sin inscripción vio el aviso de evento lleno. Las pruebas automatizadas cubrieron duplicados y solicitudes simultáneas por el último cupo. | VERIFIED FOR LESSON SLICE |
| UC-004 / FR-REG-006–008 / BR-REG-005–006 | My Registrations y Cancel POST limitado al usuario autenticado | Una cancelación devolvió un cupo. Después de cancelar el evento, el segundo participante pudo quitar su inscripción antes de la hora de inicio y el primero conservó la suya. | VERIFIED FOR LESSON SLICE |
| FR-SRH-004 / FR-SRH-008 | `EventDetailsViewModel` y vista Details | Los conteos cambiaron al inscribirse y cancelar. El enlace directo del evento cancelado siguió mostrando sus detalles y el aviso de cancelación. | VERIFIED FOR LESSON SLICE |
| FR-EVT-011 / BR-EVT-008 | `DeleteConfirmed` con comprobación de inscripciones | La prueba HTTP confirmó que se rechaza el borrado de un borrador con una inscripción y se conservan ambos registros. | VERIFIED FOR LESSON SLICE |
| FR-EVT-004 / FR-EVT-006 / BR-EVT-009 | Edit con transacción y validación del mínimo de capacidad | Con dos inscripciones, Edit rechazó una capacidad de 1 y conservó la de 2. Luego aceptó una capacidad de 3 y el evento siguió publicado con un cupo libre. | VERIFIED FOR LESSON SLICE |
| NFR-REL-001–003 / AC-005 / AC-009 | Restricciones de SQL Server y transacciones coordinadas | Las pruebas verificaron los datos guardados cuando dos solicitudes competían por el último cupo y cuando una inscripción coincidía con un cambio de capacidad. | PARTIAL |
| AC-004 | Register, My Registrations y Cancel | En Chrome se verificaron la confirmación, la aparición del evento en My Registrations y la recuperación del cupo al cancelar. Se abrió My Registrations con Tab y Enter. | VERIFIED FOR LESSON SLICE |
| AC-010 | Suite acumulada de pruebas | `dotnet test .\CampusEvents.slnx` reportó 69 pruebas aprobadas y 0 fallidas. | PARTIAL |
| FR-ACC-006 | Autenticación y comprobación de propiedad | Las pruebas verificaron la redirección a Login, el rechazo de una inscripción sin token y la protección de inscripciones ajenas. | PARTIAL |
## Lesson 08 — Organizer Oversight and Administrator Workflows

**Fecha:** 2026-12-06

**Entorno:** Windows, .NET 10, SQL Server Express LocalDB y Chrome.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| UC-006 / FR-REG-009–010 | `EventsController.Registrations` y vista Event Registrations | El Organizer vio los datos del participante y los conteos de su evento. Las pruebas HTTP comprobaron que un Organizer sin acceso recibe 404 y que una cuenta con ambos roles puede consultar inscripciones de otro organizador. | VERIFIED FOR LESSON SLICE |
| FR-ADM-001 / BR-AUT-003–004 | Controladores `Admin`, `AdminUsers` y `AdminCategories` protegidos por rol | Las pruebas HTTP comprobaron que una cuenta Participant recibe Access Denied en las cuatro rutas administrativas. | VERIFIED FOR LESSON SLICE |
| FR-ADM-002 / UC-007 | `GrantOrganizer` y `RemoveOrganizer` | En sesiones nuevas, la cuenta de prueba obtuvo acceso a Organizer Events al recibir el rol y recibió Access Denied tras perderlo. La prueba automatizada comprobó que se conservaron la identidad y el propietario del evento. | VERIFIED FOR LESSON SLICE |
| FR-ADM-003 / UC-008 | Panel paginado de eventos de administración | El panel mostró eventos Draft, Published y Cancelled con su organizador. Se probaron tamaños de página de 25 y 50 y se rechazó el tamaño 7. Quedó pendiente la navegación manual con 57 eventos. | PARTIAL |
| FR-ADM-004 / FR-EVT-010 / UC-008 | `AdminController.CancelEvent` | Al cancelar un evento de prueba de otro organizador, quedó como Cancelled con el mismo propietario. Las pruebas cubrieron el rechazo por estado, hora de inicio y ausencia de token antiforgery. | VERIFIED FOR LESSON SLICE |
| FR-ADM-005–006 / BR-CAT-001 | Formularios de categorías y migración `EnforceCategoryNameUniqueness` | En SSMS se comprobaron `nvarchar(100)` e `IX_Categories_Name`. El formulario rechazó `music lesson 08` cuando ya existía `Music Lesson 08`. Las pruebas cubrieron duplicados al crear y editar, y el rechazo por el índice de SQL Server. | VERIFIED FOR LESSON SLICE |
| FR-ADM-007 / BR-CAT-002 | Confirmación de borrado y clave foránea restrictiva | La vista avisó que una categoría en uso no podía borrarse. La categoría libre de prueba se eliminó. La prueba HTTP confirmó que la categoría en uso y su evento se conservaron. | VERIFIED FOR LESSON SLICE |
| FR-ACC-006 / AC-006–007 | Controles de acceso por rol y propietario | Las pruebas HTTP cubrieron las rutas de Participant, Organizer y Administrator que se verificaron en esta lección. | PARTIAL |
| AC-005 / AC-009–010 | Migración, controles de integridad y suite acumulada | La migración se aplicó y `dotnet test .\CampusEvents.slnx` reportó 84 pruebas aprobadas. | PARTIAL |

**Accesibilidad:** En Category Management se comprobó el foco visible con Tab y que los nombres y botones se leyeran completos en vista móvil, sin desplazamiento horizontal.
