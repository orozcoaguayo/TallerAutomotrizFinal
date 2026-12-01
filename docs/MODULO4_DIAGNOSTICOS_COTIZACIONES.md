# Módulo 4 — Diagnósticos y cotizaciones

Implementado sobre `diagnosticos`, `diagnostico_fallas`, `resultados_pruebas`,
`observaciones_diagnostico`, `catalogo_fallas`, `diagnostico_pruebas`, `unidades_medida`,
`cotizaciones`, `versiones_cotizacion`, `detalle_cotizacion`, `autorizaciones_cotizacion`,
`autorizaciones_cliente`, `impuestos` y `catalogo_servicios`. Sin cambios de esquema.

## Diagnósticos

| Recurso | Endpoints |
|---|---|
| Diagnósticos | `GET /api/diagnosticos`, `GET /api/diagnosticos/{id}`, `POST /api/diagnosticos`, `PUT /api/diagnosticos/{id}`, `PATCH /api/diagnosticos/{id}/estatus` |
| Fallas detectadas | `POST /api/diagnosticos/{id}/fallas`, `DELETE /api/diagnosticos/{id}/fallas/{idDiagnosticoFalla}` |
| Resultados de pruebas | `POST /api/diagnosticos/{id}/resultados`, `DELETE /api/diagnosticos/{id}/resultados/{idResultado}` |
| Observaciones | `POST /api/diagnosticos/{id}/observaciones`, `DELETE /api/diagnosticos/{id}/observaciones/{idObservacion}` |
| Catálogos | `GET/POST /api/diagnosticos/catalogos/fallas`, `GET/POST /api/diagnosticos/catalogos/pruebas`, `GET .../unidades-medida`, `GET .../impuestos`, `GET .../servicios` |

Reglas:

- `diagnosticos.estatus`: `en_proceso`, `concluido`, `cancelado` (CHECK). Un diagnóstico
  cancelado no se reactiva ni acepta fallas, resultados o modificaciones.
- El técnico debe existir y estar `activo` al abrir el diagnóstico.
- `diagnostico_fallas` es UNIQUE (`id_diagnostico`, `id_falla`); `prioridad_reparacion`
  entre 1 y 5. El resultado de prueba asociado debe pertenecer al mismo diagnóstico.
- `resultados_pruebas.dentro_de_rango` se calcula con `valor_medido` y los rangos cuando
  ambos existen; si el cliente lo envía, debe coincidir con el cálculo.
- Un resultado asociado a una falla no se puede eliminar (la FK usa `NO ACTION`).
- `observaciones_diagnostico.tipo_observacion`: `hallazgo`, `recomendacion`, `advertencia`,
  `nota_interna`.
- `catalogo_fallas.sistema_afectado` y `severidad` respetan los CHECK de la base;
  `codigo_falla` es UNIQUE. `diagnostico_pruebas.codigo_prueba` es UNIQUE y
  `duracion_estimada_min > 0`.

## Cotizaciones

| Recurso | Endpoints |
|---|---|
| Cotizaciones | `GET /api/cotizaciones`, `GET /api/cotizaciones/{id}`, `POST /api/cotizaciones`, `PATCH /api/cotizaciones/{id}/estatus` |
| Versiones | `POST /api/cotizaciones/{id}/versiones` |
| Autorizaciones | `POST /api/cotizaciones/{id}/versiones/{idVersion}/autorizaciones` |

Reglas:

- `cotizaciones.estatus`: `borrador`, `enviada`, `aceptada`, `rechazada`, `vencida`,
  `cancelada` (CHECK). Transiciones permitidas: borrador→enviada/cancelada,
  enviada→aceptada/rechazada/vencida/cancelada. Una cotización cerrada no se reabre.
- Para enviar se exige al menos una versión. Se pueden agregar versiones en `borrador`
  o `enviada`; cada versión incrementa `numero_version` y es UNIQUE por cotización.
- El folio se genera en la API con prefijo `CT-` (20 caracteres, UNIQUE). Es un folio
  interno, no fiscal.
- El diagnóstico opcional debe pertenecer a la misma orden de trabajo.
- Importes calculados por concepto:
  - bruto = `cantidad × precio_unitario`
  - descuento = bruto × `descuento_pct / 100`
  - impuesto = (bruto − descuento) × `impuestos.tasa`, solo si `tipo_factor='tasa'`
    y `aplica_a='traslado'`
  - total versión = subtotal − descuento + impuestos, redondeado a 2 decimales.
- `detalle_cotizacion` requiere servicio, refacción o descripción; `cantidad > 0`,
  `precio_unitario >= 0`, `descuento_pct` entre 0 y 100.
- La autorización del cliente solo se registra cuando la cotización está `enviada` y la
  versión no tiene otra autorización. Se crea la fila en `autorizaciones_cliente`
  (`tipo_autorizacion='cotizacion'`) y en `autorizaciones_cotizacion`.
  - `aprobada` → cotización `aceptada`
  - `rechazada` → cotización `rechazada`
  - `parcial` → la cotización permanece `enviada` con el alcance aprobado registrado.

Lecturas: cualquier usuario autenticado. Escrituras: política `AdminOnly`.

## Interfaz

- Sección **Diagnósticos**: filtros por orden y estatus, alta/edición, expediente con
  fallas, resultados, observaciones y cotizaciones vinculadas, además de catálogos de
  fallas y pruebas.
- Sección **Cotizaciones**: filtros, alta, cambio de estatus, versiones con conceptos
  dinámicos, importes calculados y registro de la autorización del cliente.

## Pruebas

`tests/TallerAutomotriz.Tests/ModuloDiagnosticosTests.cs` (9 pruebas, EF InMemory):
validadores de catálogo/falla, alta de diagnóstico con técnico activo, falla duplicada,
cálculo de rango, resultado en uso, observaciones, folio `CT-`, totales con IVA y
descuento, transiciones de estatus y autorización del cliente.

Resultado de la suite completa: **51/51 pruebas correctas**, 0 errores, 0 advertencias
de compilación.
