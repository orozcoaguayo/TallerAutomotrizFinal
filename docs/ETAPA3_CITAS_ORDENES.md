# Etapa 3 — Citas, recepciones y órdenes de trabajo

Implementación sobre las tablas existentes. No se crearon tablas, columnas, migraciones ni
relaciones nuevas; la base `TallerAutomotrizDB` no se modifica.

## 1. Alcance implementado

| Módulo | Operaciones |
|---|---|
| Citas | Listado paginado con filtros, detalle, alta, reprogramación, cambio de estatus y consulta de disponibilidad del asesor. |
| Recepciones | Listado paginado, detalle, alta manual y alta desde cita con lectura de kilometraje. |
| Órdenes | Listado paginado, detalle, apertura 1:1 desde recepción, cambio de estado con historial, asignación y liberación de empleados. |
| Catálogos | Asesores/empleados activos, servicios activos, estados de orden, usuarios activos y recepciones abiertas sin orden. |

## 2. Reglas de negocio

### Citas
- El solape se valida **solo** contra `citas.id_empleado_asesor` y únicamente para citas en
  estatus `programada` o `confirmada`. Regla confirmada por el usuario.
- El intervalo se calcula con `fecha_hora_programada` y `duracion_estimada_min`; la tabla no
  almacena hora de fin.
- `duracion_estimada_min` debe ser mayor que cero (CHECK de la BD).
- Canales permitidos por CHECK: `telefono`, `presencial`, `web`, `whatsapp`.
- Estatus permitidos: `programada`, `confirmada`, `cancelada`, `atendida`, `no_asistio`.
- Cancelar exige `motivo_cancelacion` (máximo 200 caracteres).
- Una cita cerrada (`cancelada`, `atendida`, `no_asistio`) no puede reprogramarse.
- La reprogramación excluye la propia cita del cálculo de solape.
- Al convertir una cita a recepción, la cita pasa a `atendida` en la misma operación.

### Recepciones
- `folio_recepcion` es UNIQUE en la BD y no existe catálogo de series. La API genera un folio
  interno con prefijo `RC-` y verifica su unicidad. **No es un folio fiscal ni oficial.**
- `nivel_combustible` permitido: `vacio`, `1/4`, `1/2`, `3/4`, `lleno`.
- Estatus inicial: `abierta`.
- Si `id_cita` viene informado: la cita debe existir, no debe tener otra recepción, y cliente y
  vehículo deben coincidir con la cita.
- El kilometraje opcional se inserta en `historial_kilometraje` con `fuente='recepcion'` y
  `id_recepcion` de la recepción creada.

### Órdenes de trabajo
- `ordenes_trabajo.id_recepcion` es UNIQUE: una recepción genera como máximo una orden.
- `folio_orden` se genera en la API con prefijo `OT-`; no es folio fiscal.
- `tipo_orden`: `correctivo`, `preventivo`, `garantia`, `siniestro`.
- `prioridad`: `baja`, `normal`, `alta`, `urgente`.
- El estado se toma de `estados_orden`; no existe columna textual `estatus` en la orden.
- La apertura escribe la orden y su primer registro en `historial_estado_orden` en una sola
  transacción implícita de `SaveChanges`.
- El cambio de estado actualiza `ordenes_trabajo.id_estado_orden` y agrega historial con
  `id_estado_anterior`, `id_estado_nuevo`, `id_usuario`, `fecha_cambio` y comentario.
- Si el estado nuevo tiene `es_final = true`, se registra `fecha_cierre`.
- Una orden en estado final no admite más cambios.
- `id_usuario` es FK obligatoria a `usuarios`; la UI ofrece solo usuarios activos.

### Asignaciones
- `rol_asignacion`: `asesor`, `tecnico_lider`, `tecnico_apoyo`, `calidad`.
- UNIQUE (`id_orden_trabajo`, `id_empleado`, `rol_asignacion`): se rechaza duplicado activo.
- No existen horarios de asignación en la tabla. La disponibilidad de mecánicos se define como
  **sin otra asignación activa** (`fecha_liberacion IS NULL`) en una orden distinta, para roles
  `tecnico_lider` o `tecnico_apoyo`, y con `empleados.estatus='activo'`.
- Los roles `asesor` y `calidad` no consumen disponibilidad de mecánico.
- Liberar una asignación solo llena `fecha_liberacion`; no elimina la fila histórica.

## 3. Endpoints

### Citas — `/api/citas`
| Método | Ruta | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/citas` | Lista paginada (`texto`, `estatus`, `idAsesor`, `desde`, `hasta`). | Autenticado |
| GET | `/api/citas/{id}` | Detalle con servicios y recepción asociada. | Autenticado |
| GET | `/api/citas/disponibilidad` | Disponibilidad del asesor (`idAsesor`, `fechaHoraProgramada`, `duracionEstimadaMin`, `idCitaExcluir`). | Autenticado |
| GET | `/api/citas/catalogos/servicios` | Servicios activos. | Autenticado |
| GET | `/api/citas/catalogos/asesores` | Empleados activos. | Autenticado |
| POST | `/api/citas` | Alta. | AdminOnly |
| PUT | `/api/citas/{id}` | Reprogramación/edición. | AdminOnly |
| PATCH | `/api/citas/{id}/estatus` | Confirmar, cancelar, atender o no asistió. | AdminOnly |

### Recepciones — `/api/recepciones`
| Método | Ruta | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/recepciones` | Lista paginada (`texto`, `estatus`). | Autenticado |
| GET | `/api/recepciones/{id}` | Detalle. | Autenticado |
| GET | `/api/recepciones/catalogos/empleados` | Empleados activos. | Autenticado |
| POST | `/api/recepciones` | Alta manual o desde cita. | AdminOnly |

### Órdenes — `/api/ordenes`
| Método | Ruta | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/ordenes` | Lista paginada (`texto`, `idEstadoOrden`, `prioridad`). | Autenticado |
| GET | `/api/ordenes/{id}` | Detalle con recepción, asignaciones e historial. | Autenticado |
| GET | `/api/ordenes/{id}/historial` | Historial de estados. | Autenticado |
| GET | `/api/ordenes/{id}/asignaciones` | Asignaciones. | Autenticado |
| GET | `/api/ordenes/catalogos/estados` | Estados de orden. | Autenticado |
| GET | `/api/ordenes/catalogos/empleados` | Empleados activos. | Autenticado |
| GET | `/api/ordenes/catalogos/usuarios` | Usuarios activos. | Autenticado |
| GET | `/api/ordenes/catalogos/recepciones-sin-orden` | Recepciones abiertas sin orden. | Autenticado |
| POST | `/api/ordenes/desde-recepcion` | Apertura 1:1. | AdminOnly |
| PATCH | `/api/ordenes/{id}/estado` | Cambio de estado + historial. | AdminOnly |
| POST | `/api/ordenes/{id}/asignaciones` | Asignación con validación de disponibilidad. | AdminOnly |
| DELETE | `/api/ordenes/{id}/asignaciones/{asignacionId}` | Liberación lógica. | AdminOnly |

## 4. Interfaz web

Se agregaron tres secciones al menú existente: **Citas**, **Recepciones** y **Órdenes de trabajo**.
Cada una incluye filtros, paginación, mensajes de carga/error, formularios y detalle. Las claves
`citas`, `recepciones` y `ordenes` están registradas en el objeto `titles` de `app.js`.

Flujo integrado:
1. La cita se registra y puede confirmarse o cancelarse desde su detalle.
2. “Convertir a recepción” precarga cita, cliente y vehículo en el formulario de recepción.
3. La recepción genera folio y lectura de kilometraje.
4. “Crear orden” precarga la recepción en el formulario de órdenes.
5. El detalle de la orden permite cambiar estado, asignar empleados y liberar asignaciones.

## 5. Limitaciones reales del esquema

- No existe tabla de series/folios: los folios son internos y no fiscales.
- No existen columnas de hora de fin, duración real, subtotal, IVA ni total en órdenes.
- No existen horarios de asignación de mecánicos; la disponibilidad se aproxima por asignación
  activa, no por calendario.
- No existe relación directa entre `citas` y mecánicos; por diseño solo se valida el asesor.
- No se implementa timbrado CFDI ni cumplimiento fiscal.

## 6. Pruebas

`tests/TallerAutomotriz.Tests/Etapa3ServiceTests.cs` cubre con EF InMemory:

- Validadores de citas, cancelación y roles.
- Solape exclusivo del asesor, citas contiguas, otro asesor y liberación al cancelar.
- Reprogramación excluyendo la propia cita.
- Conversión cita → recepción con estatus `atendida` y kilometraje vinculado.
- Rechazo de doble recepción para una cita.
- Apertura de orden con folio y primer historial.
- Cambio de estado, cierre y bloqueo tras estado final.
- Disponibilidad de técnicos, reasignación tras liberar y rol asesor sin bloqueo.

Las pruebas de autorización comprueban 401 sin sesión en `/api/citas`, `/api/recepciones` y
`/api/ordenes`. Ninguna prueba escribe en `TallerAutomotrizDB`.
