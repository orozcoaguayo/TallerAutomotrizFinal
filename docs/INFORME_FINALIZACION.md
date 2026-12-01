# Informe de revisión y finalización de NexaSoft

**Fecha:** 1 de diciembre de 2026  
**Base revisada:** `TallerAutomotriz3-master` del ZIP recibido y el diccionario de 100 tablas en PDF/XLSX.

## Cambios implementados

- Se agregó `GET /api/dashboard`, protegido por autenticación. Consulta clientes, vehículos, citas del día y pendientes, órdenes activas, reparaciones en proceso, órdenes con estado de entrega, existencias disponibles, refacciones bajo mínimo e importes de pagos del día.
- Se reemplazaron los números y el texto de demostración estáticos del dashboard por indicadores ligados a SQL Server, con estado de carga/error y actualización desde el botón de estado.
- Se incorporó la emisión de token antifalsificación en `GET /api/auth/csrf`. El backend valida `X-CSRF-TOKEN` para POST, PUT, PATCH y DELETE bajo `/api` cuando la sesión está autenticada. El frontend obtiene el token al iniciar/restaurar sesión y lo adjunta a mutaciones. La prueba de integración solicita el token y el fixture lo usa en peticiones autenticadas.
- Se actualizó el README con instalación, configuración, inicialización de administrador, conexión SQL Server, módulos que sí tienen servicio/API/UI en la fuente, seguridad y limitaciones. Se retiró la afirmación desactualizada de que solo está terminada la Etapa 2 y la cifra de pruebas no verificada.
- No se agregó migración, ni se modificó una entidad, tabla o columna del esquema.

## Mapa funcional encontrado en el código de entrada

Hay controladores/servicios/UI para autenticación y conexión, clientes, vehículos, empleados, citas, recepciones, órdenes de trabajo, diagnósticos y cotizaciones. La solución incluye 100 clases de entidad (101 archivos .cs en la carpeta porque una entidad se divide en una declaración parcial) y pruebas para varios de estos módulos. La cantidad de clases/archivos por sí sola no acredita igualdad de columnas o restricciones frente a la base viva.

Las tablas de usuarios, roles y permisos existen en el modelo, pero la autenticación actual administra solo una cuenta inicial en archivo protegido; no constituye gestión integrada de usuarios/roles/permisos. Inventario y refacciones, compras y recepción de mercancía, pagos y caja, facturación, garantías, reportes/exportación, notificaciones y una bitácora transversal no cuentan con un conjunto completo de endpoints y flujos de usuario en esta entrega. No se presentan como implementados.

El diccionario PDF/XLSX se conservó junto con el código entregado en `docs/references`. No se ha certificado una comparación automática columna por columna entre el diccionario, el modelo EF y la base viva.

## Verificaciones y resultado real

- Se intentó `dotnet test TallerAutomotriz.sln --verbosity minimal`. El sistema operativo rechazó el lanzamiento de `dotnet` con **Acceso denegado**. Por esa razón no se ejecutaron `dotnet restore`, compilación ni pruebas; no se reporta ninguna prueba como aprobada.
- La suite existente contiene pruebas de integración que además requieren acceso al SQL Server original `TallerAutomotrizDB`. No se estableció conexión en este entorno.
- El modelo contiene declaraciones para 100 tipos de entidad; las pruebas del proyecto afirman los conteos esperados de 100 tablas, 100 entidades y 198 relaciones, pero esas aserciones no pudieron ejecutarse aquí.
- No se verificó funcionamiento HTTP del dashboard, consulta SQL, CSRF mediante una prueba en ejecución ni conexión de escritorio a la base. Requieren un runtime .NET ejecutable y, para las consultas del dashboard, la base original.
- Se conservaron los ZIP recibidos sin modificarlos. No se ejecutaron scripts SQL y no se usaron migraciones.

## Riesgos y trabajo pendiente

- Compilar y correr la suite en una máquina con .NET 8 SDK ejecutable; luego corregir cualquier error que aparezca. Ejecutar además pruebas SQL contra una copia/restauración controlada de la base existente.
- Confirmar en el diccionario y en SQL Server los nombres/semántica de estados de pago, orden y reparación. El dashboard usa las etiquetas que consume el resto del código (`programada`, `confirmada`, `en_proceso`, `cancelado`) y el texto del estado final de entrega.
- Completar módulos pendientes, autorización basada en usuarios/roles/permisos, bitácora, idempotencia/transacciones en procesos de inventario y pago, reportes, exportación y pruebas de autorización/CSRF.
- El archivo inicial de administrador es distinto de las tablas de usuario del esquema; planear una migración funcional no destructiva a esas tablas antes de usar el producto en producción.
- Probar la protección de Data Protection y cookies detrás de la configuración HTTPS/proxy que se vaya a desplegar.

## Ejecución después de habilitar .NET 8

Desde la carpeta raíz del proyecto:

```powershell
dotnet restore TallerAutomotriz.sln
dotnet build TallerAutomotriz.sln
dotnet test TallerAutomotriz.sln
dotnet run --project src/TallerAutomotriz.API
```

Configura `TallerAutomotriz:SetupToken` mediante User Secrets o variable de entorno y asegúrate de que SQL Server ya contiene la base existente. La guía completa está en `README.md`.
