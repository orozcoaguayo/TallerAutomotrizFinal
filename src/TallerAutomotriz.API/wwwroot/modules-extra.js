/* ------------------------------------------------------------------ */
/* Módulos complementarios de NexaSoft: Reparaciones, Inventario,      */
/* Compras, Caja/Pagos/Facturación, Garantías, Reportes,               */
/* Notificaciones, Usuarios/Roles (RBAC) y Bitácora de Auditoría.      */
/* ------------------------------------------------------------------ */

const extraState = {
  repActual: null,
  repOrdenActual: null,
  permisosCatalogo: [],
  rolesCatalogo: [],
  refaccionesCatalogo: [],
  almacenesCatalogo: [],
  ubicacionesCatalogo: [],
  cajasCatalogo: [],
  metodosPagoCatalogo: [],
  ordenesCompraCatalogo: []
};

function setTodayDateInputs() {
  const hoy = new Date().toISOString().slice(0, 10);
  const en90 = new Date(Date.now() + 90 * 86400000).toISOString().slice(0, 10);
  if ($('garInicio') && !$('garInicio').value) $('garInicio').value = hoy;
  if ($('garVenc') && !$('garVenc').value) $('garVenc').value = en90;
}

window.initExtraModules = async function () {
  setTodayDateInputs();
  // Precarga catálogos compartidos según permisos
  const tasks = [];
  if (hasPerm('inventario:leer')) tasks.push(loadInventarioCatalogos());
  if (hasPerm('pagos:leer')) tasks.push(loadFinanzasCatalogos());
  if (hasPerm('seguridad:leer')) tasks.push(loadSeguridadCatalogos());
  await Promise.allSettled(tasks);
  syncSharedSelects();
};

window.onExtraSectionActivated = async function (section) {
  syncSharedSelects();
  if (section === 'reparaciones' && hasPerm('reparaciones:leer')) await loadReparaciones();
  if (section === 'inventario' && hasPerm('inventario:leer')) { await loadInventarioCatalogos(); await Promise.all([loadRefacciones(), loadMovimientos()]); }
  if (section === 'compras' && hasPerm('compras:leer')) { await loadInventarioCatalogos(); await Promise.all([loadProveedores(), loadOrdenesCompra()]); }
  if (section === 'finanzas' && hasPerm('pagos:leer')) { await loadFinanzasCatalogos(); await Promise.all([loadTurnosCaja(), loadPagos(), loadFacturas()]); }
  if (section === 'garantias' && hasPerm('garantias:leer')) await loadGarantias();
  if (section === 'reportes' && hasPerm('reportes:leer')) await loadReporteOrdenes();
  if (section === 'notificaciones' && hasPerm('notificaciones:leer')) await Promise.all([loadSeguimientos(), loadRecordatorios()]);
  if (section === 'seguridad' && hasPerm('seguridad:leer')) { await loadSeguridadCatalogos(); await Promise.all([loadUsuarios(), loadRoles()]); }
  if (section === 'auditoria' && hasPerm('auditoria:leer')) await loadAuditoriaAccesos();
};

function syncSharedSelects() {
  const ordenesOpts = (state.ordenesCatalogo || []).map((o) => ({ value: o.idOrdenTrabajo, text: `${o.folioOrden} · ${o.nombreCliente}` }));
  const empOpts = (state.empleadosCatalogo || []).map((e) => ({ value: e.idEmpleado, text: e.nombreCompleto || e.nombre }));
  const cliOpts = (state.clientesCatalogo || []).map((c) => ({ value: c.idCliente, text: c.nombreRazonSocial }));
  const servOpts = (state.serviciosCatalogo || []).map((s) => ({ value: s.idServicio, text: `${s.codigoServicio} · ${s.nombreServicio}` }));
  const uniOpts = (state.unidadesCatalogo || []).map((u) => ({ value: u.idUnidadMedida, text: `${u.claveUnidad} · ${u.nombreUnidad}` }));
  const impOpts = (state.impuestosCatalogo || []).map((i) => ({ value: i.idImpuesto, text: i.nombreImpuesto }));
  const vehOpts = (state.vehiculosCatalogo || []).map((v) => ({ value: v.idVehiculo, text: `${v.vin}${v.placas ? ' · ' + v.placas : ''}` }));

  if ($('repOrdenSelect')) fillSelect($('repOrdenSelect'), ordenesOpts, false);
  if ($('repServicioSelect')) fillSelect($('repServicioSelect'), servOpts, false);
  if ($('repCalEmp')) fillSelect($('repCalEmp'), empOpts, false);

  if ($('refUnidad')) fillSelect($('refUnidad'), uniOpts, false);
  if ($('refImpuesto')) fillSelect($('refImpuesto'), impOpts, false);
  if ($('movEmpleado')) fillSelect($('movEmpleado'), empOpts, false);
  if ($('movOrden')) fillSelect($('movOrden'), ordenesOpts, true);

  if ($('ocEmpleado')) fillSelect($('ocEmpleado'), empOpts, false);
  if ($('ocImpuesto')) fillSelect($('ocImpuesto'), impOpts, false);
  if ($('recOcEmp')) fillSelect($('recOcEmp'), empOpts, false);

  if ($('cajaEmpSelect')) fillSelect($('cajaEmpSelect'), empOpts, false);
  if ($('pagoCliente')) fillSelect($('pagoCliente'), cliOpts, false);
  if ($('pagoOrden')) fillSelect($('pagoOrden'), ordenesOpts, false);
  if ($('facCliente')) fillSelect($('facCliente'), cliOpts, false);
  if ($('facOrden')) fillSelect($('facOrden'), ordenesOpts, false);
  if ($('facEmpleado')) fillSelect($('facEmpleado'), empOpts, false);
  if ($('facUnidad')) fillSelect($('facUnidad'), uniOpts, false);
  if ($('facImpuesto')) fillSelect($('facImpuesto'), impOpts, false);

  if ($('garOrden')) fillSelect($('garOrden'), ordenesOpts, false);
  if ($('histVehSelect')) fillSelect($('histVehSelect'), vehOpts, false);
  if ($('segCliente')) fillSelect($('segCliente'), cliOpts, false);
  if ($('segEmpleado')) fillSelect($('segEmpleado'), empOpts, false);
  if ($('segOrden')) fillSelect($('segOrden'), ordenesOpts, true);
}

/* --------------------- Cambio de contraseña --------------------- */
$('changePasswordForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    const res = await api('/api/auth/change-password', {
      method: 'POST',
      body: JSON.stringify({ currentPassword: $('cpCurrent').value, newPassword: $('cpNew').value })
    });
    $('cpCurrent').value = '';
    $('cpNew').value = '';
    setMessage('cpMessage', res.message || 'Contraseña actualizada.', 'ok');
  } catch (err) { setApiError('cpMessage', err); }
});

/* --------------------- Reparaciones ----------------------------- */
async function loadReparaciones() {
  try {
    const params = new URLSearchParams({ pageNumber: 1, pageSize: 20 });
    const texto = $('repSearch').value.trim();
    const estatus = $('repEstatusFilter').value;
    if (texto) params.set('texto', texto);
    if (estatus) params.set('estatus', estatus);
    const data = await api('/api/reparaciones/orden-servicios?' + params.toString());
    $('repCount').textContent = `${data.totalCount} servicio(s)`;
    $('repTableBody').innerHTML = data.items.length
      ? data.items.map((r) => `<tr>
          <td>${esc(r.folioOrden)}</td>
          <td>${esc(r.nombreServicio)}</td>
          <td>${r.cantidad}</td>
          <td>${money(r.precioAplicado)}</td>
          <td>${esc(r.estatus)}</td>
          <td>${r.totalOperaciones}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-rep-ver="${r.idOrdenServicio}">Detalle</button>
            ${r.estatus === 'pendiente' ? `<button type="button" class="btn ghost small" data-rep-est="${r.idOrdenServicio}" data-val="en_proceso">Iniciar</button>` : ''}
            ${r.estatus === 'en_proceso' ? `<button type="button" class="btn ghost small" data-rep-est="${r.idOrdenServicio}" data-val="terminado">Terminar</button>` : ''}
          </td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin servicios de reparación registrados.</td></tr>';
    setMessage('repMessage', '');
  } catch (err) { setApiError('repMessage', err); }
}

$('repSearchBtn')?.addEventListener('click', loadReparaciones);

$('repCreateForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/reparaciones/orden-servicios', {
      method: 'POST',
      body: JSON.stringify({
        idOrdenTrabajo: Number($('repOrdenSelect').value),
        idServicio: Number($('repServicioSelect').value),
        cantidad: Number($('repCantidad').value),
        precioAplicado: Number($('repPrecio').value || 0)
      })
    });
    setMessage('repCreateMessage', 'Servicio agregado a la orden.', 'ok');
    await loadReparaciones();
  } catch (err) { setApiError('repCreateMessage', err); }
});

$('repTableBody')?.addEventListener('click', async (e) => {
  const ver = e.target.closest('button[data-rep-ver]');
  if (ver) { await verReparacion(Number(ver.dataset.repVer)); return; }
  const est = e.target.closest('button[data-rep-est]');
  if (est) {
    try {
      await api(`/api/reparaciones/orden-servicios/${est.dataset.repEst}/estatus`, {
        method: 'PATCH',
        body: JSON.stringify({ estatus: est.dataset.val })
      });
      await loadReparaciones();
    } catch (err) { setApiError('repMessage', err); }
  }
});

async function verReparacion(id) {
  try {
    const d = await api(`/api/reparaciones/orden-servicios/${id}`);
    extraState.repActual = id;
    extraState.repOrdenActual = d.servicio.idOrdenTrabajo;
    $('repDetailTitle').textContent = `${d.servicio.folioOrden} · ${d.servicio.nombreServicio} (${d.servicio.estatus})`;
    $('repOpsBody').innerHTML = d.operaciones.length
      ? d.operaciones.map((op) => `<tr>
          <td>${op.secuencia}</td><td>${esc(op.nombreOperacion)}</td><td>${op.horasEstimadas}</td><td>${esc(op.estatus)}</td>
          <td class="row-actions">
            ${op.estatus !== 'terminada' ? `<button type="button" class="btn ghost small" data-op-est="${op.idOperacion}" data-val="en_proceso">En proceso</button>` : ''}
            ${op.estatus !== 'terminada' ? `<button type="button" class="btn ghost small" data-op-est="${op.idOperacion}" data-val="terminada">Terminar</button>` : ''}
          </td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin operaciones registradas.</td></tr>';
    $('repCalidadBody').innerHTML = d.pruebasCalidad.length
      ? d.pruebasCalidad.map((p) => `<tr><td>${fmtDateTime(p.fechaPrueba)}</td><td>${esc(p.nombreEmpleado)}</td><td>${esc(p.tipoPrueba)}</td><td>${esc(p.resultado)}</td><td>${esc(p.observaciones || '—')}</td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin pruebas de calidad.</td></tr>';
    $('repDetail').classList.remove('hidden');
  } catch (err) { setApiError('repMessage', err); }
}

$('repDetailClose')?.addEventListener('click', () => $('repDetail').classList.add('hidden'));

$('repOpAddBtn')?.addEventListener('click', async () => {
  if (!extraState.repActual) return;
  try {
    await api(`/api/reparaciones/orden-servicios/${extraState.repActual}/operaciones`, {
      method: 'POST',
      body: JSON.stringify({
        secuencia: Number($('repOpSec').value || 1),
        nombreOperacion: $('repOpNombre').value.trim(),
        horasEstimadas: Number($('repOpHoras').value || 1)
      })
    });
    $('repOpNombre').value = '';
    setMessage('repDetailMessage', 'Operación agregada.', 'ok');
    await verReparacion(extraState.repActual);
  } catch (err) { setApiError('repDetailMessage', err); }
});

$('repOpsBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-op-est]');
  if (!btn) return;
  try {
    await api(`/api/reparaciones/operaciones/${btn.dataset.opEst}/estatus`, {
      method: 'PATCH', body: JSON.stringify({ estatus: btn.dataset.val })
    });
    await verReparacion(extraState.repActual);
  } catch (err) { setApiError('repDetailMessage', err); }
});

$('repCalAddBtn')?.addEventListener('click', async () => {
  if (!extraState.repOrdenActual) return;
  try {
    await api(`/api/reparaciones/ordenes/${extraState.repOrdenActual}/pruebas-calidad`, {
      method: 'POST',
      body: JSON.stringify({
        idEmpleadoCalidad: Number($('repCalEmp').value),
        tipoPrueba: $('repCalTipo').value,
        resultado: $('repCalRes').value,
        observaciones: $('repCalObs').value.trim() || null
      })
    });
    $('repCalObs').value = '';
    setMessage('repDetailMessage', 'Prueba de calidad registrada.', 'ok');
    await verReparacion(extraState.repActual);
  } catch (err) { setApiError('repDetailMessage', err); }
});

/* --------------------- Inventario y Refacciones ----------------- */
async function loadInventarioCatalogos() {
  const [cats, alms, ubis, refs] = await Promise.all([
    api('/api/inventario/catalogos/categorias'),
    api('/api/inventario/catalogos/almacenes'),
    api('/api/inventario/catalogos/ubicaciones'),
    api('/api/inventario/refacciones?pageSize=100')
  ]);
  extraState.almacenesCatalogo = alms;
  extraState.ubicacionesCatalogo = ubis;
  extraState.refaccionesCatalogo = refs.items || [];

  if ($('refCategoria')) fillSelect($('refCategoria'), cats.map((c) => ({ value: c.idCategoriaRefaccion, text: c.nombreCategoria })), false);
  const refOpts = extraState.refaccionesCatalogo.map((r) => ({ value: r.idRefaccion, text: `${r.sku} · ${r.nombreRefaccion} (Stock: ${r.existenciaTotal})` }));
  const ubiOpts = ubis.map((u) => ({ value: u.idUbicacion, text: `${u.nombreAlmacen} · ${u.codigoUbicacion}` }));
  const almOpts = alms.map((a) => ({ value: a.idAlmacen, text: a.nombreAlmacen }));

  if ($('movRefaccion')) fillSelect($('movRefaccion'), refOpts, false);
  if ($('movUbicacion')) fillSelect($('movUbicacion'), ubiOpts, false);
  if ($('ocAlmacen')) fillSelect($('ocAlmacen'), almOpts, false);
  if ($('ocRefaccion')) fillSelect($('ocRefaccion'), refOpts, false);
  if ($('recOcUbicacion')) fillSelect($('recOcUbicacion'), ubiOpts, false);
}

async function loadRefacciones() {
  try {
    const params = new URLSearchParams({ pageNumber: 1, pageSize: 20 });
    if ($('refSearch').value.trim()) params.set('texto', $('refSearch').value.trim());
    if ($('refSoloBajo').checked) params.set('soloStockBajo', 'true');
    const data = await api('/api/inventario/refacciones?' + params.toString());
    $('refCount').textContent = `${data.totalCount} refacción(es)`;
    $('refTableBody').innerHTML = data.items.length
      ? data.items.map((r) => `<tr>
          <td>${esc(r.sku)}</td><td>${esc(r.nombreRefaccion)}</td><td>${esc(r.nombreCategoria)}</td>
          <td>${money(r.costoPromedio)}</td><td>${money(r.precioVenta)}</td>
          <td><strong>${r.existenciaTotal}</strong>${r.stockBajo ? ' ⚠' : ''}</td><td>${r.stockMinimo}</td>
          <td>${r.activo ? 'Sí' : 'No'}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ref-edit="${r.idRefaccion}">Editar</button>
            <button type="button" class="btn ghost small" data-ref-act="${r.idRefaccion}" data-val="${!r.activo}">${r.activo ? 'Desactivar' : 'Activar'}</button>
          </td></tr>`).join('')
      : '<tr><td colspan="9" class="empty">Sin refacciones registradas.</td></tr>';
  } catch (err) { setApiError('refMessage', err); }
}

$('refSearchBtn')?.addEventListener('click', loadRefacciones);
$('refNewBtn')?.addEventListener('click', () => {
  $('refId').value = '';
  $('refFormTitle').textContent = 'Nueva refacción';
  $('refForm').reset();
  $('refForm').classList.remove('hidden');
});
$('refCancelBtn')?.addEventListener('click', () => $('refForm').classList.add('hidden'));

$('refForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const id = $('refId').value;
  const payload = {
    idCategoriaRefaccion: Number($('refCategoria').value),
    idUnidadMedida: Number($('refUnidad').value),
    idImpuesto: Number($('refImpuesto').value),
    sku: $('refSku').value.trim(),
    nombreRefaccion: $('refNombre').value.trim(),
    fabricante: $('refFabricante').value.trim() || null,
    costoPromedio: Number($('refCosto').value || 0),
    precioVenta: Number($('refPrecio').value || 0),
    stockMinimo: Number($('refMin').value || 0),
    stockMaximo: Number($('refMax').value || 0)
  };
  try {
    await api(id ? `/api/inventario/refacciones/${id}` : '/api/inventario/refacciones', {
      method: id ? 'PUT' : 'POST', body: JSON.stringify(payload)
    });
    $('refForm').classList.add('hidden');
    setMessage('refMessage', 'Refacción guardada correctamente.', 'ok');
    await Promise.all([loadRefacciones(), loadInventarioCatalogos()]);
  } catch (err) { setApiError('refFormMessage', err); }
});

$('refTableBody')?.addEventListener('click', async (e) => {
  const ed = e.target.closest('button[data-ref-edit]');
  if (ed) {
    const r = await api(`/api/inventario/refacciones/${ed.dataset.refEdit}`);
    $('refId').value = r.idRefaccion;
    $('refFormTitle').textContent = `Editar ${r.sku}`;
    $('refSku').value = r.sku;
    $('refNombre').value = r.nombreRefaccion;
    $('refCategoria').value = r.idCategoriaRefaccion;
    $('refUnidad').value = r.idUnidadMedida;
    $('refImpuesto').value = r.idImpuesto;
    $('refFabricante').value = r.fabricante || '';
    $('refCosto').value = r.costoPromedio;
    $('refPrecio').value = r.precioVenta;
    $('refMin').value = r.stockMinimo;
    $('refMax').value = r.stockMaximo;
    $('refForm').classList.remove('hidden');
    return;
  }
  const act = e.target.closest('button[data-ref-act]');
  if (act) {
    try {
      await api(`/api/inventario/refacciones/${act.dataset.refAct}/activo`, {
        method: 'PATCH', body: JSON.stringify({ activo: act.dataset.val === 'true' })
      });
      await loadRefacciones();
    } catch (err) { setApiError('refMessage', err); }
  }
});

async function loadMovimientos() {
  try {
    const data = await api('/api/inventario/movimientos?pageSize=15');
    $('movTableBody').innerHTML = data.items.length
      ? data.items.map((m) => `<tr>
          <td>${fmtDateTime(m.fechaMovimiento)}</td><td>${esc(m.tipoMovimiento)}</td>
          <td>${esc(m.folioOrden || '—')}</td><td>${esc(m.nombreEmpleado)}</td>
          <td>${m.detalles.map((d) => `${esc(d.nombreRefaccion)} (${d.cantidad})`).join(', ')}</td>
          <td>${esc(m.observaciones || '—')}</td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin movimientos registrados.</td></tr>';
  } catch (err) { setApiError('movMessage', err); }
}

$('movForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const tipo = $('movTipo').value;
  const esEntrada = tipo === 'ajuste_entrada';
  const idUbi = Number($('movUbicacion').value);
  const ubi = extraState.ubicacionesCatalogo.find((u) => u.idUbicacion === idUbi);
  try {
    await api('/api/inventario/movimientos', {
      method: 'POST',
      body: JSON.stringify({
        tipoMovimiento: tipo,
        idEmpleadoResponsable: Number($('movEmpleado').value),
        idAlmacenOrigen: esEntrada ? null : ubi?.idAlmacen,
        idAlmacenDestino: esEntrada ? ubi?.idAlmacen : null,
        idOrdenTrabajo: tipo === 'salida_orden' && $('movOrden').value ? Number($('movOrden').value) : null,
        observaciones: $('movObs').value.trim() || null,
        detalles: [{
          idRefaccion: Number($('movRefaccion').value),
          idUbicacionOrigen: esEntrada ? null : idUbi,
          idUbicacionDestino: esEntrada ? idUbi : null,
          cantidad: Number($('movCantidad').value),
          costoUnitario: Number($('movCosto').value || 0)
        }]
      })
    });
    setMessage('movMessage', 'Movimiento registrado y existencias actualizadas.', 'ok');
    await Promise.all([loadMovimientos(), loadRefacciones(), loadInventarioCatalogos()]);
  } catch (err) { setApiError('movMessage', err); }
});

/* --------------------- Proveedores y Compras -------------------- */
async function loadProveedores() {
  try {
    const q = $('provSearch').value.trim();
    const data = await api('/api/compras/proveedores?pageSize=20' + (q ? '&texto=' + encodeURIComponent(q) : ''));
    $('provCount').textContent = `${data.totalCount} proveedor(es)`;
    $('provTableBody').innerHTML = data.items.length
      ? data.items.map((p) => `<tr>
          <td>${esc(p.razonSocial)}</td><td>${esc(p.rfc)}</td><td>${esc(p.tipoProveedor)}</td>
          <td>${p.diasCredito} d / ${money(p.limiteCredito)}</td><td>${esc(p.estatus)}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-prov-edit="${p.idProveedor}">Editar</button>
            <button type="button" class="btn ghost small" data-prov-est="${p.idProveedor}" data-val="${p.estatus === 'activo' ? 'suspendido' : 'activo'}">${p.estatus === 'activo' ? 'Suspender' : 'Activar'}</button>
          </td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin proveedores.</td></tr>';
    if ($('ocProveedor')) fillSelect($('ocProveedor'), data.items.filter((p) => p.estatus === 'activo').map((p) => ({ value: p.idProveedor, text: p.razonSocial })), false);
  } catch (err) { setApiError('provMessage', err); }
}

$('provSearchBtn')?.addEventListener('click', loadProveedores);
$('provNewBtn')?.addEventListener('click', () => { $('provId').value = ''; $('provFormTitle').textContent = 'Nuevo proveedor'; $('provForm').reset(); $('provForm').classList.remove('hidden'); });
$('provCancelBtn')?.addEventListener('click', () => $('provForm').classList.add('hidden'));

$('provForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const id = $('provId').value;
  const payload = {
    razonSocial: $('provRazon').value.trim(),
    nombreComercial: $('provComercial').value.trim() || null,
    rfc: $('provRfc').value.trim(),
    tipoProveedor: $('provTipo').value,
    diasCredito: Number($('provDias').value || 0),
    limiteCredito: Number($('provLimite').value || 0)
  };
  try {
    await api(id ? `/api/compras/proveedores/${id}` : '/api/compras/proveedores', { method: id ? 'PUT' : 'POST', body: JSON.stringify(payload) });
    $('provForm').classList.add('hidden');
    setMessage('provMessage', 'Proveedor guardado.', 'ok');
    await loadProveedores();
  } catch (err) { setApiError('provFormMessage', err); }
});

$('provTableBody')?.addEventListener('click', async (e) => {
  const ed = e.target.closest('button[data-prov-edit]');
  if (ed) {
    const p = await api(`/api/compras/proveedores/${ed.dataset.provEdit}`);
    $('provId').value = p.idProveedor;
    $('provFormTitle').textContent = `Editar ${p.razonSocial}`;
    $('provRazon').value = p.razonSocial;
    $('provComercial').value = p.nombreComercial || '';
    $('provRfc').value = p.rfc;
    $('provTipo').value = p.tipoProveedor;
    $('provDias').value = p.diasCredito;
    $('provLimite').value = p.limiteCredito;
    $('provForm').classList.remove('hidden');
    return;
  }
  const est = e.target.closest('button[data-prov-est]');
  if (est) {
    try {
      await api(`/api/compras/proveedores/${est.dataset.provEst}/estatus`, { method: 'PATCH', body: JSON.stringify({ estatus: est.dataset.val }) });
      await loadProveedores();
    } catch (err) { setApiError('provMessage', err); }
  }
});

async function loadOrdenesCompra() {
  try {
    const data = await api('/api/compras/ordenes?pageSize=20');
    extraState.ordenesCompraCatalogo = data.items || [];
    $('ocTableBody').innerHTML = data.items.length
      ? data.items.map((o) => `<tr>
          <td>${esc(o.folioOc)}</td><td>${esc(o.razonSocialProveedor)}</td><td>${esc(o.nombreAlmacen)}</td>
          <td>${money(o.totalEstimado)}</td><td>${esc(o.estatus)}</td>
          <td class="row-actions">${o.estatus === 'emitida' ? `<button type="button" class="btn ghost small" data-oc-cancel="${o.idOrdenCompra}">Cancelar</button>` : '—'}</td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin órdenes de compra.</td></tr>';
    const pendientes = data.items.filter((o) => o.estatus === 'emitida' || o.estatus === 'parcial');
    if ($('recOcSelect')) fillSelect($('recOcSelect'), pendientes.map((o) => ({ value: o.idOrdenCompra, text: `${o.folioOc} · ${o.razonSocialProveedor}` })), false);
  } catch (err) { setApiError('ocMessage', err); }
}

$('ocForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/compras/ordenes', {
      method: 'POST',
      body: JSON.stringify({
        idProveedor: Number($('ocProveedor').value),
        idEmpleadoCompra: Number($('ocEmpleado').value),
        idAlmacenDestino: Number($('ocAlmacen').value),
        condicionesPago: 'Contado',
        moneda: 'MXN',
        detalles: [{
          idRefaccion: Number($('ocRefaccion').value),
          idImpuesto: Number($('ocImpuesto').value),
          cantidadOrdenada: Number($('ocCantidad').value),
          costoUnitario: Number($('ocCosto').value),
          descuentoPct: 0
        }]
      })
    });
    setMessage('ocMessage', 'Orden de compra emitida.', 'ok');
    await loadOrdenesCompra();
  } catch (err) { setApiError('ocMessage', err); }
});

$('ocTableBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-oc-cancel]');
  if (!btn || !window.confirm('¿Cancelar orden de compra?')) return;
  try {
    await api(`/api/compras/ordenes/${btn.dataset.ocCancel}/estatus`, { method: 'PATCH', body: JSON.stringify({ estatus: 'cancelada' }) });
    await loadOrdenesCompra();
  } catch (err) { setApiError('ocMessage', err); }
});

$('recCompraForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    const idOc = Number($('recOcSelect').value);
    const oc = await api(`/api/compras/ordenes/${idOc}`);
    const idUbi = Number($('recOcUbicacion').value);
    const detalles = (oc.detalles || []).map((d) => ({
      idDetalleOrdenCompra: d.idDetalleOrdenCompra,
      idUbicacion: idUbi,
      cantidadRecibida: Math.max(0.01, d.cantidadOrdenada - d.cantidadRecibidaAcumulada),
      cantidadRechazada: 0
    }));
    await api('/api/compras/recepciones', {
      method: 'POST',
      body: JSON.stringify({
        idOrdenCompra: idOc,
        idEmpleadoRecibe: Number($('recOcEmp').value),
        folioRemision: $('recOcRemision').value.trim(),
        detalles
      })
    });
    $('recOcRemision').value = '';
    setMessage('recOcMessage', 'Mercancía recibida e inventario actualizado atómicamente.', 'ok');
    await Promise.all([loadOrdenesCompra(), loadInventarioCatalogos()]);
  } catch (err) { setApiError('recOcMessage', err); }
});

/* --------------------- Caja, Pagos y Facturación ---------------- */
async function loadFinanzasCatalogos() {
  const [cajas, metodos] = await Promise.all([api('/api/finanzas/cajas'), api('/api/finanzas/metodos-pago')]);
  extraState.cajasCatalogo = cajas;
  extraState.metodosPagoCatalogo = metodos;
  if ($('cajaSelect')) fillSelect($('cajaSelect'), cajas.filter((c) => c.activa).map((c) => ({ value: c.idCaja, text: c.nombreCaja })), false);
  if ($('pagoMetodo')) fillSelect($('pagoMetodo'), metodos.map((m) => ({ value: m.idMetodoPago, text: m.nombreMetodo })), false);
}

async function loadTurnosCaja() {
  try {
    const data = await api('/api/finanzas/caja/turnos?pageSize=15');
    $('turnosCajaBody').innerHTML = data.items.length
      ? data.items.map((t) => `<tr>
          <td>${t.idTurnoCaja}</td><td>${esc(t.nombreCaja)}</td><td>${esc(t.nombreCajero)}</td>
          <td>${fmtDateTime(t.fechaApertura)}</td><td>${money(t.fondoInicial)}</td>
          <td>${money(t.totalIngresos)}</td><td>${money(t.totalEgresos)}</td><td>${esc(t.estatus)}</td>
          <td class="row-actions">${t.estatus === 'abierto' ? `<button type="button" class="btn ghost small" data-turno-close="${t.idTurnoCaja}">Cerrar</button>` : '—'}</td></tr>`).join('')
      : '<tr><td colspan="9" class="empty">Sin turnos de caja.</td></tr>';
    const abiertos = data.items.filter((t) => t.estatus === 'abierto');
    if ($('pagoTurno')) fillSelect($('pagoTurno'), abiertos.map((t) => ({ value: t.idTurnoCaja, text: `Turno #${t.idTurnoCaja} · ${t.nombreCaja}` })), false);
  } catch (err) { setApiError('cajaMessage', err); }
}

$('turnoOpenForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/finanzas/caja/turnos', {
      method: 'POST',
      body: JSON.stringify({
        idCaja: Number($('cajaSelect').value),
        idEmpleadoCajero: Number($('cajaEmpSelect').value),
        fondoInicial: Number($('cajaFondo').value || 0)
      })
    });
    setMessage('cajaMessage', 'Turno de caja abierto.', 'ok');
    await loadTurnosCaja();
  } catch (err) { setApiError('cajaMessage', err); }
});

$('turnosCajaBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-turno-close]');
  if (!btn) return;
  const efectivo = window.prompt('Efectivo declarado al cierre:', '0');
  if (efectivo === null) return;
  try {
    await api(`/api/finanzas/caja/turnos/${btn.dataset.turnoClose}/cerrar`, {
      method: 'PATCH', body: JSON.stringify({ efectivoDeclaradoCierre: Number(efectivo || 0), estatus: 'cerrado' })
    });
    setMessage('cajaMessage', 'Turno cerrado correctamente.', 'ok');
    await loadTurnosCaja();
  } catch (err) { setApiError('cajaMessage', err); }
});

async function loadPagos() {
  try {
    const data = await api('/api/finanzas/pagos?pageSize=15');
    $('pagosTableBody').innerHTML = data.items.length
      ? data.items.map((p) => `<tr>
          <td>${esc(p.folioRecibo)}</td><td>${fmtDateTime(p.fechaPago)}</td><td>${esc(p.nombreCliente)}</td>
          <td>${esc(p.folioOrden)}</td><td>${esc(p.tipoPago)}</td><td>${money(p.montoTotal)}</td><td>${esc(p.estatus)}</td>
          <td class="row-actions">${p.estatus === 'aplicado' ? `<button type="button" class="btn ghost small" data-pago-cancel="${p.idPago}">Cancelar</button>` : '—'}</td></tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin pagos registrados.</td></tr>';
  } catch (err) { setApiError('pagoMessage', err); }
}

$('pagoForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/finanzas/pagos', {
      method: 'POST',
      body: JSON.stringify({
        idCliente: Number($('pagoCliente').value),
        idOrdenTrabajo: Number($('pagoOrden').value),
        idTurnoCaja: Number($('pagoTurno').value),
        tipoPago: $('pagoTipo').value,
        detalles: [{
          idMetodoPago: Number($('pagoMetodo').value),
          monto: Number($('pagoMonto').value),
          referencia: $('pagoRef').value.trim() || null
        }]
      })
    });
    $('pagoMonto').value = '';
    setMessage('pagoMessage', 'Pago registrado y aplicado a caja.', 'ok');
    await Promise.all([loadPagos(), loadTurnosCaja(), loadDashboard()]);
  } catch (err) { setApiError('pagoMessage', err); }
});

$('pagosTableBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-pago-cancel]');
  if (!btn || !window.confirm('¿Cancelar este pago?')) return;
  try {
    await api(`/api/finanzas/pagos/${btn.dataset.pagoCancel}/cancelar`, { method: 'PATCH' });
    await loadPagos();
  } catch (err) { setApiError('pagoMessage', err); }
});

async function loadFacturas() {
  try {
    const data = await api('/api/finanzas/facturas?pageSize=15');
    $('facturasTableBody').innerHTML = data.items.length
      ? data.items.map((f) => `<tr>
          <td>${esc(f.serie)}-${f.folio}</td><td>${fmtDateTime(f.fechaEmision)}</td><td>${esc(f.nombreCliente)}</td>
          <td>${esc(f.folioOrden)}</td><td>${money(f.subtotal)}</td><td>${money(f.impuestosTrasladados)}</td>
          <td><strong>${money(f.total)}</strong></td><td>${esc(f.estatus)}</td>
          <td class="row-actions">
            ${f.estatus === 'borrador' ? `<button type="button" class="btn ghost small" data-fac-est="${f.idFactura}" data-val="timbrada">Timbrar</button>` : ''}
            ${f.estatus !== 'cancelada' ? `<button type="button" class="btn ghost small" data-fac-est="${f.idFactura}" data-val="cancelada">Cancelar</button>` : ''}
          </td></tr>`).join('')
      : '<tr><td colspan="9" class="empty">Sin facturas registradas.</td></tr>';
  } catch (err) { setApiError('facturaMessage', err); }
}

$('facturaForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/finanzas/facturas', {
      method: 'POST',
      body: JSON.stringify({
        idCliente: Number($('facCliente').value),
        idOrdenTrabajo: Number($('facOrden').value),
        idEmpleadoEmite: Number($('facEmpleado').value),
        serie: $('facSerie').value.trim() || 'A',
        usoCfdi: 'G03',
        metodoPagoSat: 'PUE',
        moneda: 'MXN',
        detalles: [{
          idUnidadMedida: Number($('facUnidad').value),
          idImpuesto: Number($('facImpuesto').value),
          claveProdServSat: '78181500',
          descripcion: $('facDesc').value.trim(),
          cantidad: 1,
          precioUnitario: Number($('facPrecio').value),
          descuento: 0
        }]
      })
    });
    setMessage('facturaMessage', 'Factura interna creada.', 'ok');
    await loadFacturas();
  } catch (err) { setApiError('facturaMessage', err); }
});

$('facturasTableBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-fac-est]');
  if (!btn) return;
  try {
    await api(`/api/finanzas/facturas/${btn.dataset.facEst}/estatus`, {
      method: 'PATCH', body: JSON.stringify({ estatus: btn.dataset.val })
    });
    await loadFacturas();
  } catch (err) { setApiError('facturaMessage', err); }
});

/* --------------------- Garantías -------------------------------- */
async function loadGarantias() {
  try {
    const data = await api('/api/garantias?pageSize=20');
    $('garCount').textContent = `${data.totalCount} garantía(s)`;
    $('garTableBody').innerHTML = data.items.length
      ? data.items.map((g) => `<tr>
          <td>${esc(g.folioGarantia)}</td><td>${esc(g.folioOrden)}</td><td>${esc(g.tipoGarantia)}</td>
          <td>${dateOnly(g.fechaInicio)} → ${dateOnly(g.fechaVencimiento)}</td><td>${esc(g.estatus)}</td>
          <td class="row-actions">
            ${g.estatus === 'vigente' ? `<button type="button" class="btn ghost small" data-gar-rec="${g.idGarantia}">Reclamar</button>` : ''}
            ${g.estatus !== 'anulada' ? `<button type="button" class="btn ghost small" data-gar-est="${g.idGarantia}" data-val="anulada">Anular</button>` : ''}
          </td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin garantías registradas.</td></tr>';
  } catch (err) { setApiError('garMessage', err); }
}

$('garForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/garantias', {
      method: 'POST',
      body: JSON.stringify({
        idOrdenTrabajo: Number($('garOrden').value),
        tipoGarantia: $('garTipo').value,
        fechaInicio: $('garInicio').value,
        fechaVencimiento: $('garVenc').value,
        kilometrajeLimite: $('garKm').value ? Number($('garKm').value) : null,
        condiciones: $('garCond').value.trim()
      })
    });
    $('garCond').value = '';
    setMessage('garMessage', 'Garantía emitida correctamente.', 'ok');
    await loadGarantias();
  } catch (err) { setApiError('garMessage', err); }
});

$('garTableBody')?.addEventListener('click', async (e) => {
  const rec = e.target.closest('button[data-gar-rec]');
  if (rec) {
    const desc = window.prompt('Descripción del problema reclamado:');
    if (!desc) return;
    try {
      await api(`/api/garantias/${rec.dataset.garRec}/reclamaciones`, {
        method: 'POST', body: JSON.stringify({ descripcionProblema: desc })
      });
      setMessage('garMessage', 'Reclamación registrada.', 'ok');
      await loadGarantias();
    } catch (err) { setApiError('garMessage', err); }
    return;
  }
  const est = e.target.closest('button[data-gar-est]');
  if (est && window.confirm('¿Anular garantía?')) {
    try {
      await api(`/api/garantias/${est.dataset.garEst}/estatus`, { method: 'PATCH', body: JSON.stringify({ estatus: est.dataset.val }) });
      await loadGarantias();
    } catch (err) { setApiError('garMessage', err); }
  }
});

/* --------------------- Reportes --------------------------------- */
async function loadReporteOrdenes() {
  try {
    const rows = await api('/api/reportes/ordenes');
    $('reportesHead').innerHTML = '<tr><th>Folio</th><th>Apertura</th><th>Estado</th><th>Cliente</th><th>VIN</th><th>Asesor</th><th>Pagado</th></tr>';
    $('reportesBody').innerHTML = rows.length
      ? rows.map((r) => `<tr><td>${esc(r.folioOrden)}</td><td>${fmtDateTime(r.fechaApertura)}</td><td>${esc(r.estado)}</td><td>${esc(r.cliente)}</td><td>${esc(r.vehiculoVin)}</td><td>${esc(r.asesor)}</td><td>${money(r.totalPagado)}</td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin órdenes.</td></tr>';
  } catch (err) { setApiError('reportesMessage', err); }
}

$('repBtnOrdenes')?.addEventListener('click', loadReporteOrdenes);

$('repBtnIngresos')?.addEventListener('click', async () => {
  try {
    const rows = await api('/api/reportes/ingresos');
    $('reportesHead').innerHTML = '<tr><th>Recibo</th><th>Fecha</th><th>Cliente</th><th>Orden</th><th>Tipo</th><th>Estatus</th><th>Monto</th></tr>';
    $('reportesBody').innerHTML = rows.length
      ? rows.map((r) => `<tr><td>${esc(r.folioRecibo)}</td><td>${fmtDateTime(r.fechaPago)}</td><td>${esc(r.cliente)}</td><td>${esc(r.folioOrden)}</td><td>${esc(r.tipoPago)}</td><td>${esc(r.estatus)}</td><td>${money(r.monto)}</td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin ingresos.</td></tr>';
  } catch (err) { setApiError('reportesMessage', err); }
});

$('repBtnInventario')?.addEventListener('click', async () => {
  try {
    const rows = await api('/api/reportes/inventario');
    $('reportesHead').innerHTML = '<tr><th>SKU</th><th>Refacción</th><th>Categoría</th><th>Disponible</th><th>Mínimo</th><th>Costo Prom.</th><th>Valor</th></tr>';
    $('reportesBody').innerHTML = rows.length
      ? rows.map((r) => `<tr><td>${esc(r.sku)}</td><td>${esc(r.nombreRefaccion)}</td><td>${esc(r.categoria)}</td><td>${r.existenciaDisponible}${r.stockBajo ? ' ⚠' : ''}</td><td>${r.stockMinimo}</td><td>${money(r.costoPromedio)}</td><td>${money(r.valorInventario)}</td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin refacciones.</td></tr>';
  } catch (err) { setApiError('reportesMessage', err); }
});

$('histVehBtn')?.addEventListener('click', async () => {
  const id = $('histVehSelect').value;
  if (!id) return;
  try {
    const data = await api(`/api/reportes/historial-vehiculo/${id}`);
    $('histVehBody').innerHTML = data.ordenes.length
      ? data.ordenes.map((o) => `<tr><td>${esc(o.folioOrden)}</td><td>${fmtDateTime(o.fechaApertura)}</td><td>${o.fechaCierre ? fmtDateTime(o.fechaCierre) : '—'}</td><td>${esc(o.estado)}</td><td>${esc(o.tipoOrden)}</td><td>${esc(o.asesor)}</td><td>${money(o.totalPagado)}</td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">El vehículo no tiene historial de órdenes.</td></tr>';
  } catch (err) { setApiError('reportesMessage', err); }
});

/* --------------------- Notificaciones y Seguimientos ------------ */
async function loadSeguimientos() {
  try {
    const data = await api('/api/notificaciones/seguimientos?pageSize=20');
    $('segTableBody').innerHTML = data.items.length
      ? data.items.map((s) => `<tr>
          <td>${fmtDateTime(s.fechaContacto)}</td><td>${esc(s.nombreCliente)}</td><td>${esc(s.nombreEmpleado)}</td>
          <td>${esc(s.tipoSeguimiento)}</td><td>${esc(s.canal)}</td><td>${esc(s.resultado || '—')}</td><td>${esc(s.estatus)}</td>
          <td class="row-actions">${s.estatus === 'abierto' ? `<button type="button" class="btn ghost small" data-seg-close="${s.idSeguimiento}">Cerrar</button>` : '—'}</td></tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin seguimientos.</td></tr>';
  } catch (err) { setApiError('notiMessage', err); }
}

async function loadRecordatorios() {
  try {
    const data = await api('/api/notificaciones/recordatorios?pageSize=20');
    $('recTableBody').innerHTML = data.items.length
      ? data.items.map((r) => `<tr>
          <td>${fmtDateTime(r.fechaProgramada)}</td><td>${esc(r.nombreCliente)}</td><td>${esc(r.valorContacto)}</td>
          <td>${esc(r.canal)}</td><td>${esc(r.mensaje)}</td><td>${esc(r.estatus)}</td>
          <td class="row-actions">${r.estatus === 'programado' ? `<button type="button" class="btn ghost small" data-rec-send="${r.idRecordatorio}">Marcar enviado</button>` : '—'}</td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin recordatorios.</td></tr>';
  } catch (err) { setApiError('notiMessage', err); }
}

$('segForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await api('/api/notificaciones/seguimientos', {
      method: 'POST',
      body: JSON.stringify({
        idCliente: Number($('segCliente').value),
        idEmpleado: Number($('segEmpleado').value),
        idOrdenTrabajo: $('segOrden').value ? Number($('segOrden').value) : null,
        tipoSeguimiento: $('segTipo').value,
        canal: $('segCanal').value,
        resultado: $('segRes').value.trim() || null
      })
    });
    $('segRes').value = '';
    setMessage('notiMessage', 'Seguimiento registrado.', 'ok');
    await loadSeguimientos();
  } catch (err) { setApiError('notiMessage', err); }
});

$('segTableBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-seg-close]');
  if (!btn) return;
  try {
    await api(`/api/notificaciones/seguimientos/${btn.dataset.segClose}/estatus`, { method: 'PATCH', body: JSON.stringify({ estatus: 'cerrado' }) });
    await loadSeguimientos();
  } catch (err) { setApiError('notiMessage', err); }
});

$('recTableBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-rec-send]');
  if (!btn) return;
  try {
    await api(`/api/notificaciones/recordatorios/${btn.dataset.recSend}/estatus`, { method: 'PATCH', body: JSON.stringify({ estatus: 'enviado' }) });
    await loadRecordatorios();
  } catch (err) { setApiError('notiMessage', err); }
});

/* --------------------- Usuarios y Roles (RBAC) ------------------ */
async function loadSeguridadCatalogos() {
  const [roles, perms] = await Promise.all([api('/api/roles'), api('/api/roles/permisos')]);
  extraState.rolesCatalogo = roles;
  extraState.permisosCatalogo = perms;
  if ($('usrRoleSelect')) fillSelect($('usrRoleSelect'), roles.filter((r) => r.activo).map((r) => ({ value: r.idRol, text: r.nombreRol })), false);
  const cont = $('rolPermisosContainer');
  if (cont) {
    cont.innerHTML = perms.map((p) => `<label class="check"><input type="checkbox" name="rolPerm" value="${p.idPermiso}" /> ${esc(p.clavePermiso)}</label>`).join('');
  }
}

async function loadUsuarios() {
  try {
    const q = $('usrSearch').value.trim();
    const data = await api('/api/usuarios?pageSize=20' + (q ? '&texto=' + encodeURIComponent(q) : ''));
    $('usrCount').textContent = `${data.totalCount} usuario(s)`;
    $('usrTableBody').innerHTML = data.items.length
      ? data.items.map((u) => `<tr>
          <td>${esc(u.nombreUsuario)}</td><td>${esc(u.correoElectronico)}</td><td>${esc((u.roles || []).join(', '))}</td>
          <td>${u.ultimoAcceso ? fmtDateTime(u.ultimoAcceso) : '—'}</td><td>${u.intentosFallidos}</td><td>${u.activo ? 'Sí' : 'No'}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-usr-edit="${u.idUsuario}">Editar</button>
            <button type="button" class="btn ghost small" data-usr-act="${u.idUsuario}" data-val="${!u.activo}">${u.activo ? 'Desactivar' : 'Activar'}</button>
            ${u.intentosFallidos > 0 || u.bloqueadoHasta ? `<button type="button" class="btn ghost small" data-usr-unlock="${u.idUsuario}">Desbloquear</button>` : ''}
          </td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin usuarios.</td></tr>';
  } catch (err) { setApiError('usrMessage', err); }
}

$('usrSearchBtn')?.addEventListener('click', loadUsuarios);
$('usrNewBtn')?.addEventListener('click', () => {
  $('usrId').value = '';
  $('usrFormTitle').textContent = 'Nuevo usuario';
  $('usrNombre').disabled = false;
  $('usrPassWrap').classList.remove('hidden');
  $('usrPass').required = true;
  $('usrForm').reset();
  $('usrForm').classList.remove('hidden');
});
$('usrCancelBtn')?.addEventListener('click', () => $('usrForm').classList.add('hidden'));

$('usrForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const id = $('usrId').value;
  try {
    if (id) {
      await api(`/api/usuarios/${id}`, {
        method: 'PUT',
        body: JSON.stringify({
          correoElectronico: $('usrCorreo').value.trim(),
          requiereCambioClave: $('usrReqCambio').checked,
          roleIds: [Number($('usrRoleSelect').value)]
        })
      });
    } else {
      await api('/api/usuarios', {
        method: 'POST',
        body: JSON.stringify({
          nombreUsuario: $('usrNombre').value.trim(),
          correoElectronico: $('usrCorreo').value.trim(),
          password: $('usrPass').value,
          requiereCambioClave: $('usrReqCambio').checked,
          roleIds: [Number($('usrRoleSelect').value)]
        })
      });
    }
    $('usrForm').classList.add('hidden');
    setMessage('usrMessage', 'Usuario guardado correctamente.', 'ok');
    await loadUsuarios();
  } catch (err) { setApiError('usrFormMessage', err); }
});

$('usrTableBody')?.addEventListener('click', async (e) => {
  const ed = e.target.closest('button[data-usr-edit]');
  if (ed) {
    const u = await api(`/api/usuarios/${ed.dataset.usrEdit}`);
    $('usrId').value = u.idUsuario;
    $('usrFormTitle').textContent = `Editar ${u.nombreUsuario}`;
    $('usrNombre').value = u.nombreUsuario;
    $('usrNombre').disabled = true;
    $('usrCorreo').value = u.correoElectronico;
    $('usrPassWrap').classList.add('hidden');
    $('usrPass').required = false;
    $('usrReqCambio').checked = !!u.requiereCambioClave;
    if (u.roleIds && u.roleIds.length) $('usrRoleSelect').value = u.roleIds[0];
    $('usrForm').classList.remove('hidden');
    return;
  }
  const act = e.target.closest('button[data-usr-act]');
  if (act) {
    try {
      await api(`/api/usuarios/${act.dataset.usrAct}/activo`, { method: 'PATCH', body: JSON.stringify({ activo: act.dataset.val === 'true' }) });
      await loadUsuarios();
    } catch (err) { setApiError('usrMessage', err); }
    return;
  }
  const unl = e.target.closest('button[data-usr-unlock]');
  if (unl) {
    try {
      await api(`/api/usuarios/${unl.dataset.usrUnlock}/desbloquear`, { method: 'POST' });
      setMessage('usrMessage', 'Usuario desbloqueado.', 'ok');
      await loadUsuarios();
    } catch (err) { setApiError('usrMessage', err); }
  }
});

async function loadRoles() {
  try {
    const roles = await api('/api/roles');
    extraState.rolesCatalogo = roles;
    $('rolTableBody').innerHTML = roles.length
      ? roles.map((r) => `<tr>
          <td>${esc(r.nombreRol)}</td><td>${esc(r.descripcion || '—')}</td><td>${r.esSistema ? 'Sí' : 'No'}</td>
          <td>${r.totalPermisos}</td><td>${r.totalUsuarios}</td><td>${r.activo ? 'Sí' : 'No'}</td>
          <td class="row-actions"><button type="button" class="btn ghost small" data-rol-edit="${r.idRol}">Editar</button></td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin roles.</td></tr>';
  } catch (err) { setApiError('rolMessage', err); }
}

$('rolNewBtn')?.addEventListener('click', () => {
  $('rolId').value = '';
  $('rolFormTitle').textContent = 'Nuevo rol';
  $('rolForm').reset();
  document.querySelectorAll('input[name="rolPerm"]').forEach((c) => { c.checked = false; });
  $('rolForm').classList.remove('hidden');
});
$('rolCancelBtn')?.addEventListener('click', () => $('rolForm').classList.add('hidden'));

$('rolTableBody')?.addEventListener('click', async (e) => {
  const ed = e.target.closest('button[data-rol-edit]');
  if (!ed) return;
  const r = await api(`/api/roles/${ed.dataset.rolEdit}`);
  $('rolId').value = r.idRol;
  $('rolFormTitle').textContent = `Editar rol ${r.nombreRol}`;
  $('rolNombre').value = r.nombreRol;
  $('rolDesc').value = r.descripcion || '';
  const set = new Set(r.permisoIds || []);
  document.querySelectorAll('input[name="rolPerm"]').forEach((c) => { c.checked = set.has(Number(c.value)); });
  $('rolForm').classList.remove('hidden');
});

$('rolForm')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const id = $('rolId').value;
  const permisoIds = Array.from(document.querySelectorAll('input[name="rolPerm"]:checked')).map((c) => Number(c.value));
  try {
    await api(id ? `/api/roles/${id}` : '/api/roles', {
      method: id ? 'PUT' : 'POST',
      body: JSON.stringify({ nombreRol: $('rolNombre').value.trim(), descripcion: $('rolDesc').value.trim() || null, permisoIds })
    });
    $('rolForm').classList.add('hidden');
    setMessage('rolMessage', 'Rol guardado correctamente.', 'ok');
    await Promise.all([loadRoles(), loadSeguridadCatalogos()]);
  } catch (err) { setApiError('rolFormMessage', err); }
});

/* --------------------- Bitácora de Auditoría -------------------- */
async function loadAuditoriaAccesos() {
  try {
    const data = await api('/api/auditoria/accesos?pageSize=25');
    $('audHead').innerHTML = '<tr><th>Fecha</th><th>Usuario</th><th>Evento</th><th>Módulo</th><th>IP</th><th>Detalle</th></tr>';
    $('audBody').innerHTML = data.items.length
      ? data.items.map((a) => `<tr><td>${fmtDateTime(a.fechaEvento)}</td><td>${esc(a.nombreUsuario)}</td><td>${esc(a.evento)}</td><td>${esc(a.moduloAccedido)}</td><td>${esc(a.direccionIp)}</td><td>${esc(a.detalle || '—')}</td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin registros de acceso.</td></tr>';
  } catch (err) { setApiError('audMessage', err); }
}

$('audBtnAccesos')?.addEventListener('click', loadAuditoriaAccesos);

$('audBtnCambios')?.addEventListener('click', async () => {
  try {
    const data = await api('/api/auditoria/cambios?pageSize=25');
    $('audHead').innerHTML = '<tr><th>Fecha</th><th>Usuario</th><th>Tabla</th><th>Registro</th><th>Acción</th><th>Valores nuevos</th></tr>';
    $('audBody').innerHTML = data.items.length
      ? data.items.map((c) => `<tr><td>${fmtDateTime(c.fechaCambio)}</td><td>${esc(c.nombreUsuario)}</td><td>${esc(c.tablaAfectada)}</td><td>${esc(c.idRegistro)}</td><td>${esc(c.accion)}</td><td>${esc(c.valoresNuevos || '—')}</td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin registros de cambios.</td></tr>';
  } catch (err) { setApiError('audMessage', err); }
});

$('audBtnIntentos')?.addEventListener('click', async () => {
  try {
    const data = await api('/api/auditoria/intentos?pageSize=25');
    $('audHead').innerHTML = '<tr><th>Fecha</th><th>Usuario intentado</th><th>Resultado</th><th>IP</th></tr>';
    $('audBody').innerHTML = data.items.length
      ? data.items.map((i) => `<tr><td>${fmtDateTime(i.fechaIntento)}</td><td>${esc(i.nombreUsuarioIntentado)}</td><td>${esc(i.resultado)}</td><td>${esc(i.direccionIp)}</td></tr>`).join('')
      : '<tr><td colspan="4" class="empty">Sin intentos registrados.</td></tr>';
  } catch (err) { setApiError('audMessage', err); }
});

$('audBtnSesiones')?.addEventListener('click', async () => {
  try {
    const data = await api('/api/auditoria/sesiones?soloActivas=true&pageSize=25');
    $('audHead').innerHTML = '<tr><th>ID</th><th>Usuario</th><th>IP</th><th>Inicio</th><th>Expira</th><th>Acciones</th></tr>';
    $('audBody').innerHTML = data.items.length
      ? data.items.map((s) => `<tr><td>${s.idSesion}</td><td>${esc(s.nombreUsuario)}</td><td>${esc(s.direccionIp)}</td><td>${fmtDateTime(s.fechaInicio)}</td><td>${fmtDateTime(s.fechaExpiracion)}</td><td><button type="button" class="btn ghost small" data-ses-rev="${s.idSesion}">Revocar</button></td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin sesiones activas.</td></tr>';
  } catch (err) { setApiError('audMessage', err); }
});

$('audBody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('button[data-ses-rev]');
  if (!btn || !window.confirm('¿Revocar esta sesión?')) return;
  try {
    await api(`/api/auditoria/sesiones/${btn.dataset.sesRev}/revocar`, { method: 'POST' });
    setMessage('audMessage', 'Sesión revocada.', 'ok');
    $('audBtnSesiones').click();
  } catch (err) { setApiError('audMessage', err); }
});
