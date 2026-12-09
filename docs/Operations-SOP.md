# Procedimiento de despliegue de CEMS

| Etapa | Qué hacer | Qué dejar registrado |
| --- | --- | --- |
| Aprobar | Confirmar quién prepara y revisa el cambio, cuál es el entorno de destino y cuándo se realizará el despliegue. | Aprobación, commit del release y hash SHA-256 del paquete. |
| Preparar | Confirmar la base SQL de destino, las migraciones aplicadas, la configuración protegida y los permisos de las cuentas. Confirmar con el DBA el punto de recuperación. | Base de destino, última migración aplicada, responsable del respaldo y punto de recuperación. |
| Desplegar | Aplicar la migración revisada con la cuenta autorizada para migraciones. Después, publicar el paquete Release aprobado. | Versión publicada, comandos ejecutados y resultado de cada paso. |
| Verificar | Abrir el catálogo, probar el inicio de sesión y comprobar los flujos de Organizer y Participant con datos de prueba. Confirmar los permisos y que los cambios esperados se guarden en SQL Server. | Resultados de las pruebas, versión del esquema e IDs de solicitud para las fallas observadas. |
| Responder | Si falla el arranque o una prueba crítica, detener el despliegue y avisar al operador. Si el esquema sigue siendo compatible, volver a la versión anterior de la aplicación. Si hay pérdida de datos o incompatibilidad, coordinar la recuperación con el DBA. | Falla observada, evidencia, responsable y decisión tomada. |

**Estado** — Despliegue manual y por GitHub Actions verificados en Azure. El 9 de diciembre de 2026, [CEMS Azure Deploy #1](https://github.com/angelx3800/CampusEventstr/actions/runs/48306674956) pasó las pruebas, desplegó el commit 8976069 y verificó /Events.

## Paquete Release local — Lesson 09

- Fecha: 2026-12-06
- Entorno: Windows, SDK .NET 10.0.404
- Archivo: `artifacts/CampusEvents-Release.tar`
- SHA-256: `4ED27AD2E599BFEB31A983B7F1C502F3760DEC60778748C76136862A5B8591E2`
- Origen: copia de trabajo local previa al commit de la Lesson 09.

## Paquete Release de GitHub Actions — Lesson 09

- Ejecución: [CEMS CI — PR #1](https://github.com/angelx3800/CampusEventstr/actions/runs/47694284600)
- Resultado: 84 pruebas ejecutadas, 84 aprobadas y 0 fallidas, según `CemsCi.trx`.
- Artefacto: `cems-release.zip`
- SHA-256: `4EBC40CF350B6D61BFDD748A40816900E5B23878FE24DB6C5C041C641C5E4F65`
- Commit de compilación: `310e549f79d9e1e484c4a13d2b475a9d3a207178`
- Consulta la evidencia de Azure en [RTM.MD](../RTM.MD).