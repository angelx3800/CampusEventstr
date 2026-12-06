# Recuperación y respuesta a incidentes de CEMS

## Diagnóstico de una interrupción

1. Anota la hora, el entorno, la ruta afectada, el código HTTP y el ID de solicitud si aparece.
2. Confirma que la aplicación esté activa y que el paquete desplegado corresponda al release aprobado.
3. Si aparece un HTTP 500, busca el ID de solicitud en los registros autorizados para identificar la causa.
4. Si falla la conexión SQL, confirma con el operador el servidor y la base configurados. Si hay sospecha de un esquema incompatible, pide al DBA que compare `__EFMigrationsHistory` con las migraciones del release.
5. Si el catálogo abre vacío, comprueba si hay eventos publicados que todavía no hayan comenzado. Si la consulta falla, conserva el ID de solicitud y escala al operador.
6. Antes de aplicar migraciones, restaurar datos o cambiar la configuración, coordina la decisión con el operador y el DBA.

## Restauración en una base aislada

1. El DBA autoriza la práctica y selecciona el respaldo, el punto de recuperación y una base de prueba separada.
2. Restaura el respaldo en esa base y restringe el acceso a los operadores autorizados.
3. Verifica eventos de muestra, inscripciones vigentes, cuentas y roles de Identity, relaciones entre eventos y categorías, y `__EFMigrationsHistory`.
4. Registra el resultado y el tiempo de recuperación. Protege la copia restaurada y elimínala según la política aprobada.

**RPO:** Pérdida máxima de datos aceptable. Pendiente de aprobación por el DBA y el responsable del servicio.

**RTO:** Tiempo objetivo para recuperar el servicio. Pendiente de aprobación por el operador y el responsable del servicio.

**Ensayo de recuperación — ejercicio de mesa**

- **Escenario simulado:** Después de un despliegue, `/Events` devuelve HTTP 500. El registro asociado al ID de solicitud indica que falta una tabla.
- **Diagnóstico:** El operador identifica la versión desplegada y la base configurada. El DBA compara `__EFMigrationsHistory` con las migraciones del release.
- **Decisión esperada:** Si la base es incorrecta, el operador corrige la configuración aprobada. Si falta una migración, el DBA revisa el cambio y confirma el punto de recuperación antes de aplicarlo.
- **Verificación esperada:** El operador comprueba que `/Events` devuelve HTTP 200 y muestra los eventos publicados y próximos esperados.
- **Alcance:** Simulación documentada. La restauración real y la medición del tiempo de recuperación siguen pendientes.

## Incidente de acceso a datos de participantes

**Escenario:** Se detecta que una cuenta de administrador se asignó el rol Organizer y luego intentó consultar la lista de participantes de un evento ajeno.

1. El responsable de seguridad revisa los registros disponibles y confirma si la consulta fue rechazada o si hubo acceso a datos.
2. Si se sospecha que la cuenta fue comprometida, seguridad coordina la restricción de la cuenta, la revocación de sesiones y la revisión de credenciales o claves.
3. Conserva la hora, los identificadores de cuenta y evento, la acción, el resultado y el ID de solicitud en un espacio de acceso restringido.
4. Si pudo haber exposición de datos, escala al responsable institucional de privacidad. Las notificaciones y la retención de evidencia siguen la política institucional.
5. Antes de cerrar el incidente, verifica los roles y permisos, documenta la recuperación y asigna las correcciones pendientes.