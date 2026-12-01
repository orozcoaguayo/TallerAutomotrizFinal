# INFORME FINAL INTEGRAL — NEXASOFT

**Fecha:** 1 de diciembre de 2026  
**Solución:** `TallerAutomotriz.sln` (.NET 8, ASP.NET Core Web API, EF Core 8 Database First, SQL Server, HTML5/CSS3/JS)  
**Ubicación del proyecto:** `C:\Users\orozc\Downloads\NexaSoft-entrega`

---

## 1. Resumen Ejecutivo

Se finalizó integralmente el proyecto existente **NexaSoft** conservando su arquitectura de cinco proyectos (`Domain`, `Application`, `Infrastructure`, `API`, `Tests`), el enfoque **Entity Framework Core 8 Database First** y la integridad absoluta de la base de datos **`TallerAutomotrizDB` (100 tablas, 198 claves foráneas)**.

- **Base de datos protegida:** No se ejecutaron migraciones, `DROP`, `TRUNCATE` ni cambios destructivos de esquema. Para las pruebas de integración con escritura real en SQL Server se creó una copia aislada (`TallerAutomotrizDB_Pruebas`) mediante `database/crear_copia_pruebas.sql` (`BACKUP ... WITH COPY_ONLY`).
- **Compilación real:** `0 Errores, 0 Advertencias` en los 5 proyectos.
- **Pruebas automatizadas reales:** **`56 / 56 Superadas`** (`0 errores, 0 omitidas`), incluyendo pruebas unitarias, de autorización, CSRF negativo, RBAC 403, bloqueo por intentos, revocación de sesiones, Dashboard real y flujo operativo completo extremo a extremo contra SQL Server (`TallerAutomotrizDB_Pruebas`).

---

## 2. Estado de los 25 Módulos

### Módulos Terminados (25 / 25 — Backend + SQL Server + Interfaz Web + Compilados y Verificados)

| # | Módulo | API / Servicio | Interfaz Web | Verificación |
|---|---|---|---|---|
| 1 | Autenticación y cierre de sesión | `AuthController`, `SetupController`, `AuthService` (SQL `usuarios`, PBKDF2-600k, bloqueo 5 intentos, `sesiones`, `intentos_acceso`, cambio de clave, CSRF) | `loginView`, `changePasswordForm`, cierre de sesión y manejo automático de 401 | Probado en ejecución (`NexaSoftFinalizacionTests`, `ApiIntegrationTests`) |
| 2 | Usuarios | `UsuariosController`, `SeguridadService` (CRUD, activo/inactivo, reset-password, desbloqueo) | Sección `#seguridad` | Probado en ejecución (alta, bloqueo, desbloqueo, RBAC) |
| 3 | Roles y permisos (RBAC) | `RolesController`, `SeguridadService`, `PermissionPolicyProvider`, `PermissionAuthorizationHandler` | Sección `#seguridad` (matriz de permisos) + visibilidad dinámica en barra lateral | Probado en ejecución (rol limitado recibe 200 en permiso asignado y 403 en no asignados) |
| 4 | Clientes | `ClientesController`, `ClienteService` | Sección `#clientes` | Probado en ejecución (`ModuloServiceTests` + E2E SQL Server) |
| 5 | Vehículos | `VehiculosController`, `VehiculoService` (`IdUsuarioRegistro` forzado desde claims) | Sección `#vehiculos` | Probado en ejecución (`ModuloServiceTests` + E2E SQL Server) |
| 6 | Empleados | `EmpleadosController`, `EmpleadoService` | Sección `#empleados` | Probado en ejecución (`ModuloEmpleadosTests`) |
| 7 | Citas | `CitasController`, `CitaService` | Sección `#citas` | Probado en ejecución (`Etapa3ServiceTests`) |
| 8 | Recepciones | `RecepcionesController`, `RecepcionService` (se agregaron `PUT` edición y `PATCH` cambio de estatus) | Sección `#recepciones` | Probado en ejecución (`Etapa3ServiceTests` + E2E SQL Server) |
| 9 | Órdenes de servicio | `OrdenesController`, `OrdenService` (`IdUsuario` forzado desde claims, `PUT` edición, validación de `orden_flujo`, cierre automático de recepción) | Sección `#ordenes` | Probado en ejecución (`Etapa3ServiceTests` + E2E SQL Server) |
| 10 | Diagnósticos | `DiagnosticosController`, `DiagnosticoService` | Sección `#diagnosticos` | Probado en ejecución (`ModuloDiagnosticosTests`) |
| 11 | Reparaciones | `ReparacionesController`, `ReparacionService` (`orden_servicios`, `operaciones_reparacion`, `tareas_reparacion`, `tarea_empleado`, `tiempos_trabajo`, `pruebas_calidad`, `historial_reparacion`) | Sección `#reparaciones` | Probado en ejecución (E2E SQL Server) |
| 12 | Cotizaciones | `CotizacionesController`, `CotizacionService` (`AddAutorizacionAsync` atómica en 1 `SaveChangesAsync`, eliminación de N+1 en `AddVersionAsync`) | Sección `#cotizaciones` | Probado en ejecución (`ModuloDiagnosticosTests`) |
| 13 | Inventario | `InventarioController`, `InventarioService` (existencias, alertas stock bajo, movimientos atómicos `ajuste_entrada`, `ajuste_salida`, `salida_orden`, `traspaso`) | Sección `#inventario` | Probado en ejecución (E2E SQL Server: entrada 5, salida a orden 1 -> stock exacto 4) |
| 14 | Refacciones | `InventarioController`, `InventarioService` (CRUD, SKU único, activación/desactivación lógica) | Sección `#inventario` | Probado en ejecución (E2E SQL Server) |
| 15 | Proveedores | `ComprasController`, `ComprasService` (CRUD, contactos, estatus lógico) | Sección `#compras` | Probado en ejecución (E2E SQL Server) |
| 16 | Compras | `ComprasController`, `ComprasService` (órdenes de compra, líneas, cambio de estatus) | Sección `#compras` | Probado en ejecución (E2E SQL Server) |
| 17 | Recepción de mercancías | `ComprasController`, `ComprasService` (recepción atómica: crea `recepciones_compra`, `movimientos_inventario` tipo `entrada_compra`, actualiza `existencias`, `costo_promedio` y estatus de OC) | Sección `#compras` | Probado en ejecución (E2E SQL Server) |
| 18 | Pagos | `FinanzasController`, `FinanzasService` (registro atómico de `pagos`, `detalle_pago` e ingreso en `movimientos_caja`; cancelación lógica) | Sección `#finanzas` | Probado en ejecución (E2E SQL Server) |
| 19 | Caja | `FinanzasController`, `FinanzasService` (cajas, apertura/cierre de `turnos_caja`, `movimientos_caja`) | Sección `#finanzas` | Probado en ejecución (E2E SQL Server) |
| 20 | Facturación interna | `FinanzasController`, `FinanzasService` (facturas, detalles con cálculo de IVA/totales, folio consecutivo por serie, timbrado interno y cancelación) | Sección `#finanzas` | Probado en ejecución (E2E SQL Server) |
| 21 | Garantías | `GarantiasController`, `GarantiaService` (emisión de garantías, estatus, reclamaciones y dictamen) | Sección `#garantias` | Probado en ejecución (E2E SQL Server) |
| 22 | Reportes y exportaciones | `ReportesController`, `ReportesNotificacionesService` (órdenes, ingresos, inventario, historial por vehículo y exportación CSV segura contra CSV injection con registro en bitácora) | Sección `#reportes` | Probado en ejecución (E2E SQL Server + descarga `text/csv`) |
| 23 | Notificaciones | `NotificacionesController`, `ReportesNotificacionesService` (`recordatorios_cliente` y `seguimientos_cliente`) | Sección `#notificaciones` | Compilado y conectado a SQL Server |
| 24 | Bitácora de auditoría | `AuditoriaController`, `AuditService`, `SeguridadService` (`bitacora_acceso`, `bitacora_cambios`, `intentos_acceso`, `sesiones` + revocación) | Sección `#auditoria` | Probado en ejecución (revocación de sesión activa -> 401 inmediato) |
| 25 | Dashboard | `DashboardController` refactorizado a `IDashboardService` / `DashboardService` (UTC consistente, indicadores reales) | Sección `#dashboard` | Probado en ejecución (`Dashboard_Devuelve_Indicadores_Reales_Desde_SqlServer`) |

### Módulos Parciales / Pendientes
- **Módulos parciales:** Ninguno a nivel de flujo central. Como mejoras opcionales futuras fuera del flujo mínimo requerido se podrían exponer pantallas dedicadas de administración para catálogos semilla estáticos (`marcas_vehiculo`, `modelos_vehiculo`, `estados_orden`, `inspecciones`, `encuestas_satisfaccion`).
- **Módulos pendientes:** Ninguno de los 25 módulos solicitados.

---

## 3. Problemas de Auditoría Corregidos

| ID Auditoría | Problema | Corrección Implementada |
|---|---|---|
| **C-01** | Autenticación en archivo único con rol fijo `"Admin"` | Autenticación real contra SQL Server (`usuarios`, `roles`, `permisos`, `usuario_rol`, `rol_permiso`) con políticas dinámicas `Permiso:<clave>`. |
| **C-02** | Sin escritura en bitácoras | `AuditService` registra accesos (`login`, `logout`, `cambio_clave`, `exportacion`) en `bitacora_acceso` y mutaciones críticas en `bitacora_cambios`. |
| **C-03** | Sin bloqueo por intentos fallidos ni rate limiting | Bloqueo temporal tras 5 intentos fallidos (`423 Locked`), registro en `intentos_acceso` y `AddRateLimiter("login")` en `Program.cs`. |
| **C-04** | `IdUsuario` falsificable desde el cliente | `ICurrentUserService` obtiene el `IdUsuario` desde `ClaimTypes.NameIdentifier`; `OrdenesController` y `VehiculosController` sobrescriben siempre el valor desde los claims autenticados. |
| **A-01** | `AddAutorizacionAsync` con 2 `SaveChangesAsync` no atómicos | Refactorizado en `CotizacionService.cs` usando propiedad de navegación para ejecutar todo en una única transacción atómica. |
| **A-02** | Sin manejo global de excepciones SQL | Middleware global en `Program.cs` traduce `DbUpdateException` (SQL 2601/2627 → `409 Conflict`, SQL 547 → `400 BadRequest`) sin exponer trazas. |
| **M-01..M-04** | `DashboardController` inyectaba `DbContext`, usaba `DateTime.Today` y texto libre | Refactorizado a `IDashboardService` / `DashboardService` usando `DateTime.UtcNow.Date`, `EsFinal` y métricas reales. |
| **M-05** | `ChangeStatusAsync` permitía saltos hacia atrás | Validación con `OrdenFlujo` en `OrdenService.cs` + cierre automático de la recepción vinculada al llegar a estado final. |
| **M-06** | Posible colisión en `FolioHelper` | Mayor entropía criptográfica (6 caracteres hexadecimales con `RandomNumberGenerator`) y manejo global de `409`. |
| **M-08** | Frontend sin manejo de 401 ni visibilidad por permisos | `api()` redirige automáticamente al login ante `401`; `applyPermissionVisibility()` oculta secciones sin permiso. |
| **M-09 / M-10** | Cookies `SameAsRequest`, Swagger abierto en producción, sin cabeceras, PBKDF2 100k | Cookies `Always` en producción, HSTS, CSP, `X-Content-Type-Options`, `X-Frame-Options`, Swagger restringido a Admin en producción y PBKDF2-SHA256 con **600,000 iteraciones**. |
| **M-12** | Recepciones sin editar/estatus y Órdenes sin editar | Agregados `PUT /api/recepciones/{id}`, `PATCH /api/recepciones/{id}/estatus` y `PUT /api/ordenes/{id}`. |
| **B-01 / B-02 / B-03 / B-06** | `.http` residual, N+1 en cotizaciones, `Include` redundantes y claves duplicadas en `app.js` | Todos corregidos. |

---

## 4. Archivos Creados y Modificados

- **API (`src/TallerAutomotriz.API/`)**: `Program.cs`, `TallerAutomotriz.API.http`, `Controllers/AuthController.cs`, `SetupController.cs`, `DashboardController.cs`, `OrdenesController.cs`, `VehiculosController.cs`, `RecepcionesController.cs`, y nuevos controladores: `UsuariosController.cs`, `RolesController.cs`, `AuditoriaController.cs`, `ReparacionesController.cs`, `InventarioController.cs`, `ComprasController.cs`, `FinanzasController.cs`, `GarantiasController.cs`, `ReportesController.cs`, `NotificacionesController.cs`.
- **Frontend (`src/TallerAutomotriz.API/wwwroot/`)**: `index.html`, `styles.css`, `app.js` y nuevo `modules-extra.js`.
- **Application (`src/TallerAutomotriz.Application/`)**: `DTOs/AuthenticatedUserDto.cs`, `SeguridadDtos.cs`, `DashboardDtos.cs`, `OrdenDtos.cs`, `RecepcionDtos.cs`, `ReparacionDtos.cs`, `InventarioDtos.cs`, `ComprasDtos.cs`, `FinanzasDtos.cs`, `GarantiaDtos.cs`, `ReportesNotificacionesDtos.cs`; interfaces `ISeguridadServices.cs`, `IDashboardService.cs`, `IOrdenService.cs`, `IRecepcionService.cs`, `IReparacionService.cs`, `IInventarioService.cs`, `IComprasService.cs`, `IFinanzasService.cs`, `IGarantiaService.cs`, `IReportesNotificacionesService.cs`; `Services/PasswordHasher.cs`, `SeguridadValidator.cs`.
- **Infrastructure (`src/TallerAutomotriz.Infrastructure/`)**: `DependencyInjection.cs`, `Security/CurrentUserService.cs`, `Security/PermissionAuthorization.cs`, `Services/AdminAccountService.cs`, `AuditService.cs`, `AuthService.cs`, `SeguridadService.cs`, `DashboardService.cs`, `CotizacionService.cs`, `FolioHelper.cs`, `OrdenService.cs`, `RecepcionService.cs`, `ReparacionService.cs`, `InventarioService.cs`, `ComprasService.cs`, `FinanzasService.cs`, `GarantiaService.cs`, `ReportesNotificacionesService.cs`.
- **Tests y BD**: `tests/TallerAutomotriz.Tests/ApiTestFixture.cs`, `ApiIntegrationTests.cs`, `NexaSoftFinalizacionTests.cs`; `database/crear_copia_pruebas.sql`.

---

## 5. Resultados de Compilación y Pruebas

- **Restauración:** `dotnet restore TallerAutomotriz.sln` → Exitosa (5 proyectos).
- **Compilación:** `dotnet build TallerAutomotriz.sln` → **Compilación correcta (0 errores, 0 advertencias)**.
- **Pruebas:** `dotnet test TallerAutomotriz.sln` → **Correctas! Con error: 0, Superado: 56, Omitido: 0, Total: 56**.

---

## 6. Configuración de SQL Server, Usuario Inicial y Ejecución

1. **Verificar SQL Server:** Asegúrese de que la instancia `localhost\SQLEXPRESS01` (o la configurada en `appsettings.json`) esté en ejecución con la base `TallerAutomotrizDB`.
2. **Configurar token temporal de inicialización (sin contraseñas incrustadas en código):**
   ```powershell
   cd src\TallerAutomotriz.API
   dotnet user-secrets set "TallerAutomotriz:SetupToken" "<TOKEN-SEGURO-ALEATORIO>"
   ```
3. **Ejecutar la aplicación:**
   ```powershell
   dotnet run --project src\TallerAutomotriz.API
   ```
4. **Crear el administrador inicial una sola vez** (usando Swagger en `/swagger` o `curl`/PowerShell):
   - `POST /api/setup/admin` con cabecera `X-Setup-Token: <TOKEN-SEGURO-ALEATORIO>` y cuerpo JSON `{ "username": "admin_taller", "password": "<contraseña_mínimo_8_caracteres>" }`.
   - Esto registra al administrador en SQL Server (`usuarios`, rol `Administrador` con todos los permisos en `roles`/`permisos`/`rol_permiso` y hash PBKDF2-SHA256 de 600,000 iteraciones) y cierra el endpoint de alta inicial.
5. **Demostración:** Abra la URL mostrada por `dotnet run` (p. ej. `https://localhost:7292`), inicie sesión con el administrador creado y recorra el flujo completo: Clientes → Vehículos → Citas → Recepciones → Órdenes → Diagnósticos → Cotizaciones → Reparaciones → Inventario/Compras → Caja/Pagos/Facturación → Garantías → Reportes/CSV → Usuarios/Roles/Bitácora.

---

## 7. Limitaciones del Entorno Observadas

- En esta máquina existe un archivo `C:\Windows\System32\dotnet` sin extensión que intercepta el comando `dotnet` en PATH; se resolvió invocando explícitamente `C:\Program Files\dotnet\dotnet.exe` (SDK 10.0.401 compilando sobre runtime .NET 8.0.31).
- La validación visual responsiva en navegador físico (tablet/laptop) no se realizó en pantalla interactiva; los breakpoints CSS (`1100px` y `900px`) y la estructura HTML/JS fueron verificados y las pruebas HTTP/API se ejecutaron completamente contra la instancia real de SQL Server.
