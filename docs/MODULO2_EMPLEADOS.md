# Módulo 2 — Empleados y recursos humanos

Implementado sobre `empleados`, `puestos`, `especialidades`, `empleado_especialidad`,
`certificaciones_empleado`, `turnos`, `horarios_empleado`, `asistencias` y
`vacaciones_empleado`. Sin cambios de esquema.

## Operaciones

| Recurso | Endpoints |
|---|---|
| Empleados | `GET /api/empleados`, `GET /api/empleados/{id}`, `POST /api/empleados`, `PUT /api/empleados/{id}`, `PATCH /api/empleados/{id}/estatus` |
| Especialidades del empleado | `POST /api/empleados/{id}/especialidades`, `DELETE /api/empleados/{id}/especialidades/{idEspecialidad}` |
| Certificaciones | `POST /api/empleados/{id}/certificaciones`, `DELETE /api/empleados/{id}/certificaciones/{idCertificacion}` |
| Horarios | `POST /api/empleados/{id}/horarios`, `DELETE /api/empleados/{id}/horarios/{idHorario}` |
| Asistencias | `POST /api/empleados/{id}/asistencias` |
| Ausencias | `POST /api/empleados/{id}/vacaciones`, `PATCH /api/empleados/{id}/vacaciones/{idVacacion}/estatus` |
| Catálogos | `GET/POST /api/empleados/catalogos/puestos`, `GET/POST /api/empleados/catalogos/especialidades`, `GET/POST /api/empleados/catalogos/turnos` |

Lecturas: cualquier usuario autenticado. Escrituras: política `AdminOnly`.

## Reglas de negocio

- `empleados.estatus` permitido: `activo`, `baja`, `licencia` (CHECK).
- `numero_empleado`, `curp`, `rfc` y `nss` son UNIQUE: se validan antes de guardar y se
  devuelve 409 con mensaje claro.
- CURP 18, RFC 13, NSS 11 caracteres; `salario_diario > 0`; ingreso posterior al nacimiento.
- `puestos.area` permitido: `Recepción`, `Taller`, `Almacén`, `Caja`, `Administración`, `Compras`.
- `empleado_especialidad.nivel_dominio`: `basico`, `intermedio`, `avanzado`, `experto`.
  La clave es compuesta (`id_empleado`, `id_especialidad`): el alta funciona como upsert.
- `horarios_empleado.dia_semana` entre 1 y 7; UNIQUE (`id_empleado`, `dia_semana`,
  `fecha_inicio_vigencia`).
- `asistencias` es UNIQUE (`id_empleado`, `fecha`): el registro del mismo día actualiza la fila.
- `vacaciones_empleado.tipo_ausencia`: `vacaciones`, `permiso`, `incapacidad`.
  Estatus: `solicitada`, `aprobada`, `rechazada`, `cancelada`.
- Aprobar una ausencia exige `id_empleado_autoriza`; una solicitud cerrada no se reabre.
- `certificaciones_empleado.fecha_vencimiento` no puede ser anterior a la emisión.
- No se eliminan empleados con historial: se cambia su estatus (baja lógica).

## Interfaz

Nueva sección **Empleados** con listado, filtros, paginación, alta/edición, expediente y
catálogos. El expediente permite agregar/quitar especialidades, certificaciones y horarios,
registrar asistencias y solicitar/aprobar/rechazar ausencias.

## Pruebas

`tests/TallerAutomotriz.Tests/ModuloEmpleadosTests.cs` verifica validadores, normalización de
CURP/RFC, duplicados UNIQUE, upsert de especialidad, horario duplicado, asistencia del mismo
día, aprobación de vacaciones con autorizador y validación de puestos. Todo con EF InMemory.
