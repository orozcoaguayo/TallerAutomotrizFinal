# NexaSoft · Gestión de Taller Automotriz

API y aplicación web para administrar operaciones de un taller. La solución existente conserva su arquitectura de cinco proyectos, sus entidades de Entity Framework Core Database First y el esquema SQL Server existente. No se incluyen migraciones ni scripts para modificar el esquema.

## Tecnologías y estructura

- C#, ASP.NET Core Web API y .NET 8
- SQL Server y EF Core 8 (Database First)
- HTML, CSS y JavaScript en `src/TallerAutomotriz.API/wwwroot`
- Swagger/OpenAPI
- Proyectos `API`, `Application`, `Domain`, `Infrastructure` y `Tests`

## Requisitos

- Windows y .NET 8 SDK
- Visual Studio 2022 (opcional)
- SQL Server con la base `TallerAutomotrizDB` existente y accesible desde la computadora que ejecuta la API
- El usuario de base de datos necesita permisos de lectura y escritura para las funciones que se vayan a utilizar

La solución conserva 100 entidades para el esquema. La verificación de tablas y relaciones requiere la base original. No ejecutar migraciones para “crear” la base.

## Configuración y ejecución

Desde `src/TallerAutomotriz.API`, configura un token temporal para inicializar la primera cuenta:

```powershell
dotnet user-secrets init
dotnet user-secrets set "TallerAutomotriz:SetupToken" "<token-largo-aleatorio>"
```

La cadena inicial de ejemplo está en `appsettings.json` y apunta a `localhost\SQLEXPRESS01`. Para otro servidor, cambia la conexión en **Configuración del sistema → Conexión a base de datos**, o configura `TallerAutomotriz__DefaultConnection`. La pantalla admite autenticación de Windows y SQL Server; prueba la conexión antes de guardar. Las credenciales de SQL Server se protegen con ASP.NET Core Data Protection y no se devuelven al navegador.

```powershell
dotnet restore TallerAutomotriz.sln
dotnet build TallerAutomotriz.sln
dotnet run --project src/TallerAutomotriz.API
```

La configuración del servidor y las cuentas cifradas se guardan en `App_Data`. Protege ese directorio y las claves de Data Protection con permisos del sistema operativo y respaldos de acceso restringido. En Windows, las claves se protegen con DPAPI.

Inicializa el primer administrador una sola vez con `POST /api/setup/admin`, enviando `X-Setup-Token` y un JSON con `username` y `password`. El endpoint queda cerrado una vez creada la cuenta. La contraseña se deriva con PBKDF2-SHA256 y el archivo se protege con Data Protection. El token no tiene valor predeterminado: configúralo fuera del repositorio y cámbialo/elíminalo después del alta inicial.

Ejecuta la interfaz en la URL HTTPS mostrada por `dotnet run` y consulta `/swagger` para el contrato actual.

## Seguridad

- Las rutas operativas requieren una sesión autenticada; las mutaciones están restringidas al rol administrador.
- La sesión usa cookie HttpOnly y el frontend obtiene un token antifalsificación desde `GET /api/auth/csrf`, que envía en `X-CSRF-TOKEN` para solicitudes POST, PUT, PATCH y DELETE autenticadas.
- Conserva HTTPS en despliegues y protege `App_Data`; en producción no uses certificados de desarrollo ni secretos versionados.
- Las rutas de alta inicial y acceso están exentas de sesión porque se protegen con token de inicialización y credenciales, respectivamente.

## Funciones presentes en esta entrega

- Administración de clientes, contactos y direcciones; vehículos, propietarios, kilometraje y documentos.
- Empleados y expedientes relacionados.
- Citas y disponibilidad de asesores; recepciones; órdenes de trabajo, estados e historial; diagnósticos y cotizaciones/autorización.
- Configuración y prueba de conexión SQL Server.
- Dashboard con indicadores consultados desde SQL Server (`GET /api/dashboard`).
- Token CSRF para las operaciones autenticadas basadas en cookie.

El código fuente define entidades para más módulos que los que tienen una interfaz/API operativa. Inventario y refacciones, compras, pagos, facturación, garantías, reportes, notificaciones y una bitácora transversal aún requieren implementación. La existencia de tablas o entidades no significa que esos flujos estén terminados. La autenticación actual crea un administrador inicial protegido en archivo; aún no integra las tablas `Usuarios`, `Roles` y `Permisos` del esquema como sistema completo de usuarios.

## Pruebas

```powershell
dotnet test TallerAutomotriz.sln
```

Las pruebas de integración incluyen verificaciones que necesitan SQL Server y la base original. Para ejecutar toda la suite, habilita esa instancia y configura una conexión con permisos adecuados. Consulta [`docs/INFORME_FINALIZACION.md`](docs/INFORME_FINALIZACION.md) para el resultado observado en el entorno de preparación y las limitaciones conocidas.

## Diccionario de datos

El diccionario entregado por el usuario está en el ZIP original separado. La fuente mapea las 100 entidades EF Core; revisa el PDF/XLSX del diccionario junto al contexto en `src/TallerAutomotriz.Infrastructure/Persistence`. No se altera el esquema mediante esta entrega.
