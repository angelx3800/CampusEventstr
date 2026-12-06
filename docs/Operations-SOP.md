# Procedimiento de despliegue de CEMS

| Etapa | Qué hacer | Qué dejar registrado |
| --- | --- | --- |
| Aprobar | Confirmar quién prepara y revisa el cambio, cuál es el entorno de destino y cuándo se realizará el despliegue. | Aprobación, commit del release y hash SHA-256 del paquete. |
| Preparar | Confirmar la base SQL de destino, las migraciones aplicadas, la configuración protegida y los permisos de las cuentas. Confirmar con el DBA el punto de recuperación. | Base de destino, última migración aplicada, responsable del respaldo y punto de recuperación. |
| Desplegar | Aplicar la migración revisada con la cuenta autorizada para migraciones. Después, publicar el paquete Release aprobado. | Versión publicada, comandos ejecutados y resultado de cada paso. |
| Verificar | Abrir el catálogo, probar el inicio de sesión y comprobar los flujos de Organizer y Participant con datos de prueba. Confirmar los permisos y que los cambios esperados se guarden en SQL Server. | Resultados de las pruebas, versión del esquema e IDs de solicitud para las fallas observadas. |
| Responder | Si falla el arranque o una prueba crítica, detener el despliegue y avisar al operador. Si el esquema sigue siendo compatible, volver a la versión anterior de la aplicación. Si hay pérdida de datos o incompatibilidad, coordinar la recuperación con el DBA. | Falla observada, evidencia, responsable y decisión tomada. |

**Estado:** Procedimiento preparado. La verificación en el host publicado sigue pendiente.
## Paquete Release — Lesson 09

- Fecha: 2026-12-06
- Entorno: Windows, SDK .NET 10.0.404
- Archivo: `artifacts/CampusEvents-Release.tar`
- SHA-256: `4ED27AD2E599BFEB31A983B7F1C502F3760DEC60778748C76136862A5B8591E2`
- Commit de origen: pendiente de confirmar después de guardar los cambios de la Lesson 09.
- Despliegue: pendiente para la Lesson 10.