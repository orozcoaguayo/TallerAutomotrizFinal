const state = {
  user: null,
  csrfToken: null,
  clientesPage: 1,
  vehiculosPage: 1,
  citasPage: 1,
  recepcionesPage: 1,
  ordenesPage: 1,
  empleadosPage: 1,
  diagnosticosPage: 1,
  cotizacionesPage: 1,
  clienteActual: null,
  vehiculoActual: null,
  citaActual: null,
  ordenActual: null,
  empleadoActual: null,
  diagnosticoActual: null,
  cotizacionActual: null,
  cotLineas: [],
  modelos: [],
  clientesCatalogo: [],
  vehiculosCatalogo: [],
  usuariosCatalogo: [],
  asesoresCatalogo: [],
  empleadosCatalogo: [],
  serviciosCatalogo: [],
  estadosCatalogo: [],
  citasActivas: [],
  puestosCatalogo: [],
  especialidadesCatalogo: [],
  turnosCatalogo: [],
  ordenesCatalogo: [],
  fallasCatalogo: [],
  pruebasCatalogo: [],
  unidadesCatalogo: [],
  impuestosCatalogo: [],
  diagnosticosCatalogo: []
};

const $ = (id) => document.getElementById(id);

async function api(path, options = {}) {
  const method = (options.method || 'GET').toUpperCase();
  const headers = { 'Content-Type': 'application/json', ...(options.headers || {}) };
  if (state.csrfToken && ['POST', 'PUT', 'PATCH', 'DELETE'].includes(method)) {
    headers['X-CSRF-TOKEN'] = state.csrfToken;
  }
  const response = await fetch(path, {
    credentials: 'same-origin',
    ...options,
    headers
  });
  const text = await response.text();
  let data = null;
  try { data = text ? JSON.parse(text) : null; } catch { data = { message: text }; }
  if (!response.ok) {
    if (response.status === 401 && !path.startsWith('/api/auth/login') && !path.startsWith('/api/auth/me')) {
      showLogin();
      setMessage('loginMessage', 'Tu sesión expiró o fue revocada. Inicia sesión nuevamente.', 'error');
    }
    const error = new Error(data?.message || `Error HTTP ${response.status}`);
    error.status = response.status;
    error.data = data;
    throw error;
  }
  return data;
}

function hasPerm(clave) {
  if (!state.user) return false;
  const roles = state.user.roles || [];
  if (state.user.role === 'Admin' || roles.includes('Admin') || roles.includes('Administrador')) return true;
  return (state.user.permisos || []).includes(clave);
}

function applyPermissionVisibility() {
  document.querySelectorAll('.nav-item[data-perm]').forEach((btn) => {
    const allowed = hasPerm(btn.dataset.perm);
    btn.classList.toggle('hidden', !allowed);
  });
}

function setMessage(id, text, kind = '') {
  const el = $(id);
  if (!el) return;
  el.textContent = text || '';
  el.className = `message ${kind}`.trim();
}

function showApp(user) {
  state.user = user;
  $('loginView').classList.add('hidden');
  $('appView').classList.remove('hidden');
  const rolesText = (user.roles && user.roles.length) ? ` (${user.roles.join(', ')})` : '';
  $('currentUser').textContent = `${user.username}${rolesText}`;
  applyPermissionVisibility();
  if (user.requiereCambioClave) {
    setMessage('dashboardMessage', 'Tu cuenta requiere cambiar la contraseña en Configuración del sistema.', 'error');
  }
}

function showLogin() {
  state.user = null;
  state.csrfToken = null;
  $('appView').classList.add('hidden');
  $('loginView').classList.remove('hidden');
}

function setBadge(result) {
  const badge = $('connectionBadge');
  if (!result) {
    badge.textContent = 'Estado desconocido';
    badge.className = 'badge unknown';
    return;
  }
  const ok = !!result.success;
  badge.textContent = ok ? `Conectado · ${result.tableCount ?? '?'} tablas` : 'Sin conexión';
  badge.className = `badge ${ok ? 'ok' : 'error'}`;
}

function applyAuthVisibility() {
  const sqlAuth = $('authType').value === 'SqlServer';
  $('userField').classList.toggle('hidden', !sqlAuth);
  $('passwordField').classList.toggle('hidden', !sqlAuth);
}

function readForm() {
  return {
    server: $('server').value.trim(),
    instance: $('instance').value.trim(),
    database: $('database').value.trim(),
    authenticationType: $('authType').value,
    username: $('username').value.trim() || null,
    password: $('password').value || null,
    encrypt: $('encrypt').checked,
    trustServerCertificate: $('trustCert').checked
  };
}

function fillForm(config) {
  $('server').value = config.server || '';
  $('instance').value = config.instance || '';
  $('database').value = config.database || '';
  $('authType').value = config.authenticationType;
  $('username').value = config.username || '';
  $('password').value = '';
  $('encrypt').checked = !!config.encrypt;
  $('trustCert').checked = !!config.trustServerCertificate;
  $('configOrigin').textContent = config.isUsingDefaultConfiguration
    ? 'Configuración predeterminada'
    : 'Configuración guardada';
  applyAuthVisibility();
}

async function loadConfig() {
  try {
    fillForm(await api('/api/system/database'));
  } catch (error) {
    setMessage('connectionMessage', error.message, 'error');
  }
}

async function loadStatus() {
  try {
    setBadge(await api('/api/system/database/status'));
  } catch { setBadge(null); }
}

$('loginForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  setMessage('loginMessage', 'Validando…');
  try {
    const user = await api('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ username: $('loginUser').value, password: $('loginPass').value })
    });
    state.csrfToken = (await api('/api/auth/csrf')).requestToken;
    showApp(user);
    await Promise.all([loadDashboard(), loadConfig(), loadStatus(), loadCatalogos(), loadClientes(), loadVehiculos()]);
    await loadEtapa3Catalogos();
    await loadEmpleadosCatalogos();
    await loadModulo4Catalogos();
    await Promise.all([loadCitas(), loadRecepciones(), loadOrdenes(), loadEmpleados(), loadDiagnosticos(), loadCotizaciones()]);
    if (typeof window.initExtraModules === 'function') await window.initExtraModules();
  } catch (error) {
    setMessage('loginMessage', error.message, 'error');
  }
});

$('logoutBtn').addEventListener('click', async () => {
  try { await api('/api/auth/logout', { method: 'POST' }); } catch {}
  showLogin();
});

document.querySelectorAll('.nav-item').forEach((button) => {
  button.addEventListener('click', () => {
    document.querySelectorAll('.nav-item').forEach((b) => b.classList.remove('active'));
    button.classList.add('active');
    const section = button.dataset.section;
    document.querySelectorAll('.content-section').forEach((s) => s.classList.add('hidden'));
    $(section).classList.remove('hidden');
    const titles = {
      dashboard: ['Panel principal', 'Resumen del sistema'],
      clientes: ['Clientes', 'Alta, edición, contactos y direcciones'],
      vehiculos: ['Vehículos', 'Vehículos, propietarios, kilometraje y documentos'],
      empleados: ['Empleados', 'Expediente, especialidades, horarios, asistencias y ausencias'],
      citas: ['Citas', 'Agenda, reprogramación, cancelación y conversión a recepción'],
      recepciones: ['Recepciones', 'Ingreso del vehículo, kilometraje y folio interno'],
      ordenes: ['Órdenes de trabajo', 'Apertura, estados, historial y asignación de técnicos'],
      diagnosticos: ['Diagnósticos', 'Síntomas, fallas, pruebas y observaciones por orden'],
      cotizaciones: ['Cotizaciones', 'Versiones, conceptos, importes y autorización del cliente'],
      reparaciones: ['Reparaciones', 'Servicios de orden, operaciones, tareas y pruebas de calidad'],
      inventario: ['Refacciones e Inventario', 'Catálogo de refacciones, existencias y movimientos'],
      compras: ['Proveedores y Compras', 'Proveedores, órdenes de compra y recepción de mercancías'],
      finanzas: ['Caja, Pagos y Facturación', 'Turnos de caja, cobros y facturación interna'],
      garantias: ['Garantías', 'Pólizas de garantía y dictamen de reclamaciones'],
      reportes: ['Reportes y Exportación', 'Consultas operativas, historial por vehículo y descarga CSV'],
      notificaciones: ['Notificaciones y Seguimiento', 'Recordatorios a clientes y seguimiento post-servicio'],
      seguridad: ['Usuarios y Roles', 'Gestión de cuentas, roles y permisos RBAC'],
      auditoria: ['Bitácora de Auditoría', 'Accesos, cambios, intentos y sesiones activas'],
      general: ['Configuración del sistema', 'Preferencias generales y cambio de contraseña'],
      connection: ['Conexión a base de datos', 'Configuración central de SQL Server']
    };
    const meta = titles[section] || [section, ''];
    $('sectionTitle').textContent = meta[0];
    $('sectionSubtitle').textContent = meta[1];
    if (typeof window.onExtraSectionActivated === 'function') {
      window.onExtraSectionActivated(section);
    }
  });
});

$('authType').addEventListener('change', applyAuthVisibility);
$('togglePassword').addEventListener('click', () => {
  const input = $('password');
  const reveal = input.type === 'password';
  input.type = reveal ? 'text' : 'password';
  $('togglePassword').textContent = reveal ? 'Ocultar' : 'Mostrar';
});

$('testBtn').addEventListener('click', async () => {
  setMessage('connectionMessage', 'Probando conexión real…');
  try {
    const result = await api('/api/system/database/test', {
      method: 'POST', body: JSON.stringify(readForm())
    });
    setMessage('connectionMessage', result.message, result.success ? 'ok' : 'error');
    setBadge(result);
  } catch (error) { setMessage('connectionMessage', error.message, 'error'); }
});

$('saveBtn').addEventListener('click', async () => {
  setMessage('connectionMessage', 'Guardando configuración cifrada…');
  try {
    const result = await api('/api/system/database/save', {
      method: 'PUT', body: JSON.stringify(readForm())
    });
    setMessage('connectionMessage', result.message, 'ok');
    fillForm(result.configuration);
    await loadStatus();
  } catch (error) { setMessage('connectionMessage', error.message, 'error'); }
});

$('restoreBtn').addEventListener('click', async () => {
  setMessage('connectionMessage', 'Restaurando configuración anterior…');
  try {
    const result = await api('/api/system/database/restore', { method: 'POST' });
    setMessage('connectionMessage', result.message, 'ok');
    fillForm(result.configuration);
    await loadStatus();
  } catch (error) { setMessage('connectionMessage', error.message, 'error'); }
});

$('refreshStatus').addEventListener('click', () => Promise.all([loadStatus(), loadDashboard()]));

/* ------------------------------------------------------------------ */
/* Etapa 2: Clientes y Vehículos                                       */
/* ------------------------------------------------------------------ */

function setApiError(id, error) {
  const errors = Array.isArray(error.data?.errors) ? error.data.errors : [];
  const detail = errors.length ? ' ' + errors.join(' | ') : '';
  setMessage(id, (error.message || 'Error inesperado') + detail, 'error');
}

function esc(value) {
  return String(value ?? '').replace(/[&<>"']/g, (ch) => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  })[ch]);
}

function money(value) {
  return Number(value || 0).toLocaleString('es-MX', { style: 'currency', currency: 'MXN' });
}

function dateOnly(value) { return value ? String(value).slice(0, 10) : '—'; }
function datetimeLocal(value) { return value ? String(value).slice(0, 16) : ''; }

function fillSelect(select, options, includeEmpty) {
  const previous = select.value;
  select.innerHTML = (includeEmpty ? '<option value="">Todos</option>' : '') +
    options.map((o) => `<option value="${esc(o.value)}">${esc(o.text)}</option>`).join('');
  if (previous && options.some((o) => String(o.value) === String(previous))) select.value = previous;
}

function todayLocal() {
  const now = new Date();
  const offset = now.getTimezoneOffset() * 60000;
  return new Date(now.getTime() - offset).toISOString().slice(0, 16);
}

async function loadDashboard() {
  try {
    const data = await api('/api/dashboard');
    const values = {
      dashboardClientes: data.totalClientes,
      dashboardVehiculos: data.totalVehiculos,
      dashboardCitas: data.citasHoy,
      dashboardPendientes: data.citasPendientes,
      dashboardOrdenes: data.ordenesActivas,
      dashboardReparaciones: data.reparacionesEnProceso,
      dashboardEntregados: data.vehiculosEntregados,
      dashboardStock: Number(data.inventarioDisponible).toLocaleString('es-MX'),
      dashboardBajos: data.productosBajos,
      dashboardIngresos: money(data.ingresosRegistrados)
    };
    Object.entries(values).forEach(([id, value]) => { $(id).textContent = value ?? '0'; });
    $('dashboardUpdated').textContent = `Datos actualizados · ${new Date(data.fecha).toLocaleDateString('es-MX')}`;
    setMessage('dashboardMessage', '');
  } catch (error) {
    setMessage('dashboardMessage', `No fue posible cargar los indicadores: ${error.message}`, 'error');
  }
}

/* --------------------------- Clientes ------------------------------ */

async function loadClientes() {
  try {
    const params = new URLSearchParams({ pageNumber: state.clientesPage, pageSize: 10 });
    const texto = $('clienteSearch').value.trim();
    const activo = $('clienteActivoFilter').value;
    const tipo = $('clienteTipoFilter').value;
    if (texto) params.set('texto', texto);
    if (activo) params.set('activo', activo);
    if (tipo) params.set('tipoPersona', tipo);

    const data = await api('/api/clientes?' + params.toString());
    const body = $('clientesTableBody');
    body.innerHTML = data.items.length
      ? data.items.map((c) => `<tr>
          <td>${esc(c.nombreRazonSocial)}</td>
          <td>${esc(c.tipoPersona)}</td>
          <td>${esc(c.rfc || '—')}</td>
          <td>${money(c.limiteCredito)}</td>
          <td>${c.activo ? 'Sí' : 'No'}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ver="${c.idCliente}">Ver</button>
            <button type="button" class="btn ghost small" data-editar="${c.idCliente}">Editar</button>
            <button type="button" class="btn ghost small" data-activo="${c.idCliente}" data-value="${!c.activo}">${c.activo ? 'Desactivar' : 'Activar'}</button>
          </td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin clientes para los filtros actuales.</td></tr>';

    $('clientesCount').textContent = `${data.totalCount} registro(s)`;
    $('clientesPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('clientesPrev').disabled = data.pageNumber <= 1;
    $('clientesNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('clientesMessage', '');
  } catch (error) { setApiError('clientesMessage', error); }
}

async function verCliente(id) {
  try {
    const d = await api('/api/clientes/' + id);
    state.clienteActual = id;
    $('clienteDetail').classList.remove('hidden');
    $('clienteDetailTitle').textContent = d.cliente.nombreRazonSocial;
    $('clienteDetailSaldo').textContent = money(d.saldoCalculado);

    $('contactosTableBody').innerHTML = d.contactos.length
      ? d.contactos.map((c) => `<tr>
          <td>${esc(c.tipoContacto)}</td><td>${esc(c.valorContacto)}</td>
          <td>${esc(c.nombreContacto || '—')}</td><td>${c.esPrincipal ? 'Sí' : 'No'}</td>
          <td><button type="button" class="btn ghost small" data-del-contacto="${c.idContactoCliente}">Eliminar</button></td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin contactos registrados.</td></tr>';

    $('direccionesTableBody').innerHTML = d.direcciones.length
      ? d.direcciones.map((x) => `<tr>
          <td>${esc(x.tipoDireccion)}</td>
          <td>${esc(x.calle)} ${esc(x.numeroExterior)}${x.numeroInterior ? ' Int. ' + esc(x.numeroInterior) : ''}, ${esc(x.colonia)}</td>
          <td>${esc(x.codigoPostal)}</td><td>${x.esPrincipal ? 'Sí' : 'No'}</td>
          <td><button type="button" class="btn ghost small" data-del-direccion="${x.idDireccionCliente}">Eliminar</button></td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin direcciones registradas.</td></tr>';
  } catch (error) { setApiError('clientesMessage', error); }
}

async function editarCliente(id) {
  try {
    const c = (await api('/api/clientes/' + id)).cliente;
    $('clienteId').value = c.idCliente;
    $('clienteTipoPersona').value = c.tipoPersona;
    $('clienteNombre').value = c.nombreRazonSocial;
    $('clienteApellidoP').value = c.apellidoPaterno || '';
    $('clienteApellidoM').value = c.apellidoMaterno || '';
    $('clienteRfc').value = c.rfc || '';
    $('clienteRegimen').value = c.regimenFiscal || '';
    $('clienteNacimiento').value = c.fechaNacimiento ? String(c.fechaNacimiento).slice(0, 10) : '';
    $('clienteLimite').value = c.limiteCredito;
    $('clienteAviso').checked = c.aceptaAvisoPrivacidad;
    $('clienteFechaAviso').value = datetimeLocal(c.fechaAceptacionAviso);
    $('clienteFormTitle').textContent = 'Editar cliente';
    $('clienteForm').classList.remove('hidden');
    $('clienteForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
  } catch (error) { setApiError('clientesMessage', error); }
}

$('clienteNewBtn').addEventListener('click', () => {
  $('clienteForm').reset();
  $('clienteId').value = '';
  $('clienteFormTitle').textContent = 'Nuevo cliente';
  $('clienteForm').classList.remove('hidden');
  setMessage('clienteFormMessage', '');
});

$('clienteCancelBtn').addEventListener('click', () => $('clienteForm').classList.add('hidden'));
$('clienteDetailClose').addEventListener('click', () => $('clienteDetail').classList.add('hidden'));
$('clienteSearchBtn').addEventListener('click', () => { state.clientesPage = 1; loadClientes(); });
$('clientesPrev').addEventListener('click', () => {
  if (state.clientesPage > 1) { state.clientesPage -= 1; loadClientes(); }
});
$('clientesNext').addEventListener('click', () => { state.clientesPage += 1; loadClientes(); });

$('clienteForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const id = $('clienteId').value;
  const body = {
    tipoPersona: $('clienteTipoPersona').value,
    nombreRazonSocial: $('clienteNombre').value,
    apellidoPaterno: $('clienteApellidoP').value.trim() || null,
    apellidoMaterno: $('clienteApellidoM').value.trim() || null,
    rfc: $('clienteRfc').value.trim() || null,
    regimenFiscal: $('clienteRegimen').value.trim() || null,
    fechaNacimiento: $('clienteNacimiento').value || null,
    limiteCredito: Number($('clienteLimite').value || 0),
    aceptaAvisoPrivacidad: $('clienteAviso').checked,
    fechaAceptacionAviso: $('clienteFechaAviso').value ? $('clienteFechaAviso').value + ':00' : null
  };
  try {
    await api(id ? '/api/clientes/' + id : '/api/clientes', {
      method: id ? 'PUT' : 'POST', body: JSON.stringify(body)
    });
    $('clienteForm').classList.add('hidden');
    setMessage('clientesMessage', 'Cliente guardado correctamente.', 'ok');
    await loadClientes();
  } catch (error) { setApiError('clienteFormMessage', error); }
});

$('clientesTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button');
  if (!btn) return;
  if (btn.dataset.ver) return verCliente(Number(btn.dataset.ver));
  if (btn.dataset.editar) return editarCliente(Number(btn.dataset.editar));
  if (btn.dataset.activo) {
    try {
      await api('/api/clientes/' + btn.dataset.activo + '/activo', {
        method: 'PATCH', body: JSON.stringify({ activo: btn.dataset.value === 'true' })
      });
      await loadClientes();
      if (state.clienteActual === Number(btn.dataset.activo)) await verCliente(state.clienteActual);
    } catch (error) { setApiError('clientesMessage', error); }
  }
});

$('contactoSaveBtn').addEventListener('click', async () => {
  if (!state.clienteActual) return;
  const body = {
    tipoContacto: $('contactoTipo').value,
    valorContacto: $('contactoValor').value.trim(),
    nombreContacto: $('contactoNombre').value.trim() || null,
    esPrincipal: $('contactoPrincipal').checked,
    aceptaNotificaciones: $('contactoNotificaciones').checked
  };
  try {
    await api(`/api/clientes/${state.clienteActual}/contactos`, { method: 'POST', body: JSON.stringify(body) });
    setMessage('contactoMessage', 'Contacto agregado.', 'ok');
    $('contactoValor').value = '';
    $('contactoNombre').value = '';
    await verCliente(state.clienteActual);
  } catch (error) { setApiError('contactoMessage', error); }
});

$('contactosTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-contacto]');
  if (!btn || !state.clienteActual) return;
  if (!window.confirm('¿Eliminar este contacto?')) return;
  try {
    await api(`/api/clientes/${state.clienteActual}/contactos/${btn.dataset.delContacto}`, { method: 'DELETE' });
    await verCliente(state.clienteActual);
  } catch (error) { setApiError('contactoMessage', error); }
});

$('direccionSaveBtn').addEventListener('click', async () => {
  if (!state.clienteActual) return;
  const body = {
    tipoDireccion: $('direccionTipo').value,
    calle: $('direccionCalle').value.trim(),
    numeroExterior: $('direccionNumExt').value.trim(),
    numeroInterior: $('direccionNumInt').value.trim() || null,
    colonia: $('direccionColonia').value.trim(),
    codigoPostal: $('direccionCp').value.trim(),
    municipio: $('direccionMunicipio').value.trim(),
    estado: $('direccionEstado').value.trim(),
    esPrincipal: $('direccionPrincipal').checked
  };
  try {
    await api(`/api/clientes/${state.clienteActual}/direcciones`, { method: 'POST', body: JSON.stringify(body) });
    setMessage('direccionMessage', 'Dirección agregada.', 'ok');
    ['direccionCalle', 'direccionNumExt', 'direccionNumInt', 'direccionColonia', 'direccionCp', 'direccionMunicipio', 'direccionEstado']
      .forEach((id) => { $(id).value = ''; });
    await verCliente(state.clienteActual);
  } catch (error) { setApiError('direccionMessage', error); }
});

$('direccionesTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-direccion]');
  if (!btn || !state.clienteActual) return;
  if (!window.confirm('¿Eliminar esta dirección?')) return;
  try {
    await api(`/api/clientes/${state.clienteActual}/direcciones/${btn.dataset.delDireccion}`, { method: 'DELETE' });
    await verCliente(state.clienteActual);
  } catch (error) { setApiError('direccionMessage', error); }
});

/* --------------------------- Vehículos ----------------------------- */

async function loadCatalogos() {
  try {
    const [modelos, clientes, usuarios] = await Promise.all([
      api('/api/vehiculos/catalogos/modelos'),
      api('/api/clientes?pageSize=100'),
      api('/api/vehiculos/catalogos/usuarios-registro')
    ]);
    state.modelos = modelos;
    state.clientesCatalogo = clientes.items;
    state.usuariosCatalogo = usuarios;

    const modeloOptions = modelos.map((m) => ({ value: m.idModelo, text: `${m.nombreModelo} · ${m.anioInicio} · ${m.tipoCombustible}` }));
    fillSelect($('vehiculoModeloFilter'), modeloOptions, true);
    fillSelect($('vehiculoModelo'), modeloOptions, false);
    fillSelect($('propCliente'), clientes.items.map((c) => ({ value: c.idCliente, text: c.nombreRazonSocial })), false);
    fillSelect($('docUsuario'), usuarios.map((u) => ({ value: u.idUsuario, text: u.nombreUsuario })), false);
  } catch { /* El arranque no debe bloquearse por un catálogo. */ }
}

async function loadVehiculos() {
  try {
    const params = new URLSearchParams({ pageNumber: state.vehiculosPage, pageSize: 10 });
    const texto = $('vehiculoSearch').value.trim();
    const activo = $('vehiculoActivoFilter').value;
    const modelo = $('vehiculoModeloFilter').value;
    if (texto) params.set('texto', texto);
    if (activo) params.set('activo', activo);
    if (modelo) params.set('idModelo', modelo);

    const data = await api('/api/vehiculos?' + params.toString());
    $('vehiculosTableBody').innerHTML = data.items.length
      ? data.items.map((v) => `<tr>
          <td>${esc(v.vin)}</td><td>${esc(v.placas || '—')}</td>
          <td>${esc(v.marca)} ${esc(v.modelo)}</td><td>${v.anioModelo}</td>
          <td>${esc(v.color)}</td><td>${v.activo ? 'Sí' : 'No'}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ver="${v.idVehiculo}">Ver</button>
            <button type="button" class="btn ghost small" data-editar="${v.idVehiculo}">Editar</button>
            <button type="button" class="btn ghost small" data-activo="${v.idVehiculo}" data-value="${!v.activo}">${v.activo ? 'Desactivar' : 'Activar'}</button>
          </td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin vehículos para los filtros actuales.</td></tr>';

    $('vehiculosCount').textContent = `${data.totalCount} registro(s)`;
    $('vehiculosPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('vehiculosPrev').disabled = data.pageNumber <= 1;
    $('vehiculosNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('vehiculosMessage', '');
  } catch (error) { setApiError('vehiculosMessage', error); }
}

async function verVehiculo(id) {
  try {
    const d = await api('/api/vehiculos/' + id);
    state.vehiculoActual = id;
    $('vehiculoDetail').classList.remove('hidden');
    $('vehiculoDetailTitle').textContent = d.vehiculo.vin;
    $('vehiculoDetailInfo').textContent =
      `${d.vehiculo.marca} ${d.vehiculo.modelo} · ${d.vehiculo.anioModelo} · ${d.vehiculo.color}`;

    $('propietarioTableBody').innerHTML = d.propietarioActual
      ? `<tr><td>${esc(d.propietarioActual.nombreCliente)}</td>
           <td>${dateOnly(d.propietarioActual.fechaInicio)}</td>
           <td>${esc(d.propietarioActual.motivoCambio)}</td></tr>`
      : '<tr><td colspan="3" class="empty">Sin propietario registrado.</td></tr>';

    $('vehiculoUltimoKm').textContent = d.ultimoKilometraje
      ? `${d.ultimoKilometraje.kilometraje.toLocaleString('es-MX')} km · ${dateOnly(d.ultimoKilometraje.fechaLectura)} · ${d.ultimoKilometraje.fuente}`
      : 'Sin lecturas registradas.';

    $('documentosTableBody').innerHTML = d.documentos.length
      ? d.documentos.map((x) => `<tr>
          <td>${esc(x.tipoDocumento)}</td><td>${esc(x.numeroDocumento || '—')}</td>
          <td>${dateOnly(x.fechaVencimiento)}</td>
          <td><button type="button" class="btn ghost small" data-del-documento="${x.idDocumentoVehiculo}">Eliminar</button></td></tr>`).join('')
      : '<tr><td colspan="4" class="empty">Sin documentos registrados.</td></tr>';

    $('propFecha').value = todayLocal().slice(0, 10);
    $('kmFecha').value = todayLocal();
  } catch (error) { setApiError('vehiculosMessage', error); }
}

async function editarVehiculo(id) {
  try {
    const v = (await api('/api/vehiculos/' + id)).vehiculo;
    $('vehiculoId').value = v.idVehiculo;
    $('vehiculoModelo').value = v.idModelo;
    $('vehiculoVin').value = v.vin;
    $('vehiculoPlacas').value = v.placas || '';
    $('vehiculoAnio').value = v.anioModelo;
    $('vehiculoColor').value = v.color;
    $('vehiculoMotor').value = v.numeroMotor || '';
    $('vehiculoFormTitle').textContent = 'Editar vehículo';
    $('vehiculoForm').classList.remove('hidden');
    $('vehiculoForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
  } catch (error) { setApiError('vehiculosMessage', error); }
}

$('vehiculoNewBtn').addEventListener('click', () => {
  $('vehiculoForm').reset();
  $('vehiculoId').value = '';
  $('vehiculoAnio').value = new Date().getFullYear();
  $('vehiculoFormTitle').textContent = 'Nuevo vehículo';
  $('vehiculoForm').classList.remove('hidden');
  setMessage('vehiculoFormMessage', '');
});

$('vehiculoCancelBtn').addEventListener('click', () => $('vehiculoForm').classList.add('hidden'));
$('vehiculoDetailClose').addEventListener('click', () => $('vehiculoDetail').classList.add('hidden'));
$('vehiculoSearchBtn').addEventListener('click', () => { state.vehiculosPage = 1; loadVehiculos(); });
$('vehiculosPrev').addEventListener('click', () => {
  if (state.vehiculosPage > 1) { state.vehiculosPage -= 1; loadVehiculos(); }
});
$('vehiculosNext').addEventListener('click', () => { state.vehiculosPage += 1; loadVehiculos(); });

$('vehiculoForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const id = $('vehiculoId').value;
  const body = {
    idModelo: Number($('vehiculoModelo').value),
    vin: $('vehiculoVin').value.trim(),
    placas: $('vehiculoPlacas').value.trim() || null,
    anioModelo: Number($('vehiculoAnio').value),
    color: $('vehiculoColor').value.trim(),
    numeroMotor: $('vehiculoMotor').value.trim() || null
  };
  try {
    await api(id ? '/api/vehiculos/' + id : '/api/vehiculos', {
      method: id ? 'PUT' : 'POST', body: JSON.stringify(body)
    });
    $('vehiculoForm').classList.add('hidden');
    setMessage('vehiculosMessage', 'Vehículo guardado correctamente.', 'ok');
    await loadVehiculos();
  } catch (error) { setApiError('vehiculoFormMessage', error); }
});

$('vehiculosTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button');
  if (!btn) return;
  if (btn.dataset.ver) return verVehiculo(Number(btn.dataset.ver));
  if (btn.dataset.editar) return editarVehiculo(Number(btn.dataset.editar));
  if (btn.dataset.activo) {
    try {
      await api('/api/vehiculos/' + btn.dataset.activo + '/activo', {
        method: 'PATCH', body: JSON.stringify({ activo: btn.dataset.value === 'true' })
      });
      await loadVehiculos();
      if (state.vehiculoActual === Number(btn.dataset.activo)) await verVehiculo(state.vehiculoActual);
    } catch (error) { setApiError('vehiculosMessage', error); }
  }
});

$('propSaveBtn').addEventListener('click', async () => {
  if (!state.vehiculoActual) return;
  const body = {
    idCliente: Number($('propCliente').value),
    fechaInicio: $('propFecha').value,
    motivoCambio: $('propMotivo').value,
    documentoAcreditacion: $('propDocumento').value.trim() || null
  };
  try {
    await api(`/api/vehiculos/${state.vehiculoActual}/propietarios`, { method: 'POST', body: JSON.stringify(body) });
    setMessage('propMessage', 'Propietario actualizado.', 'ok');
    await verVehiculo(state.vehiculoActual);
  } catch (error) { setApiError('propMessage', error); }
});

$('kmSaveBtn').addEventListener('click', async () => {
  if (!state.vehiculoActual) return;
  const body = {
    kilometraje: Number($('kmKilometraje').value),
    fechaLectura: $('kmFecha').value ? $('kmFecha').value + ':00' : null,
    fuente: $('kmFuente').value
  };
  try {
    await api(`/api/vehiculos/${state.vehiculoActual}/kilometraje`, { method: 'POST', body: JSON.stringify(body) });
    setMessage('kmMessage', 'Lectura registrada.', 'ok');
    $('kmKilometraje').value = '';
    await verVehiculo(state.vehiculoActual);
  } catch (error) { setApiError('kmMessage', error); }
});

$('docSaveBtn').addEventListener('click', async () => {
  if (!state.vehiculoActual) return;
  const body = {
    idUsuarioRegistro: Number($('docUsuario').value),
    tipoDocumento: $('docTipo').value,
    numeroDocumento: $('docNumero').value.trim() || null,
    fechaEmision: $('docEmision').value || null,
    fechaVencimiento: $('docVencimiento').value || null,
    archivoUrl: $('docUrl').value.trim()
  };
  try {
    await api(`/api/vehiculos/${state.vehiculoActual}/documentos`, { method: 'POST', body: JSON.stringify(body) });
    setMessage('docMessage', 'Documento agregado.', 'ok');
    $('docNumero').value = '';
    $('docUrl').value = '';
    await verVehiculo(state.vehiculoActual);
  } catch (error) { setApiError('docMessage', error); }
});

$('documentosTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-documento]');
  if (!btn || !state.vehiculoActual) return;
  if (!window.confirm('¿Eliminar este documento?')) return;
  try {
    await api(`/api/vehiculos/${state.vehiculoActual}/documentos/${btn.dataset.delDocumento}`, { method: 'DELETE' });
    await verVehiculo(state.vehiculoActual);
  } catch (error) { setApiError('docMessage', error); }
});

/* ------------------------------------------------------------------ */
/* Módulo 2: Empleados y recursos humanos                              */
/* ------------------------------------------------------------------ */

async function loadEmpleadosCatalogos() {
  try {
    const [puestos, especialidades, turnos, empleados] = await Promise.all([
      api('/api/empleados/catalogos/puestos'),
      api('/api/empleados/catalogos/especialidades'),
      api('/api/empleados/catalogos/turnos'),
      api('/api/empleados?pageSize=100')
    ]);

    state.puestosCatalogo = puestos;
    state.especialidadesCatalogo = especialidades;
    state.turnosCatalogo = turnos;
    state.empleadosCatalogo = empleados.items;

    const puestoOptions = puestos.map((p) => ({ value: p.idPuesto, text: `${p.nombrePuesto} · ${p.area}` }));
    fillSelect($('empPuestoFilter'), puestoOptions, true);
    fillSelect($('empPuesto'), puestoOptions, false);
    fillSelect($('empEspSelect'), especialidades.map((e) => ({ value: e.idEspecialidad, text: e.nombreEspecialidad })), false);
    fillSelect($('empCertEsp'), especialidades.map((e) => ({ value: e.idEspecialidad, text: e.nombreEspecialidad })), true);
    fillSelect($('empHorarioTurno'), turnos.map((t) => ({ value: t.idTurno, text: t.nombreTurno })), false);

    const empleadoOptions = empleados.items.map((e) => ({ value: e.idEmpleado, text: `${e.numeroEmpleado} · ${e.nombreCompleto}` }));
    $('empJefe').innerHTML = '<option value="">Sin jefe</option>' + optionList(empleadoOptions, 'value', 'text', null);
    $('empVacAutoriza').innerHTML = '<option value="">Pendiente</option>' + optionList(empleadoOptions, 'value', 'text', null);
  } catch { /* Los catálogos no bloquean el resto de la aplicación. */ }
}

async function loadEmpleados() {
  try {
    const params = new URLSearchParams({ pageNumber: state.empleadosPage, pageSize: 10 });
    const texto = $('empSearch').value.trim();
    const estatus = $('empEstatusFilter').value;
    const puesto = $('empPuestoFilter').value;
    if (texto) params.set('texto', texto);
    if (estatus) params.set('estatus', estatus);
    if (puesto) params.set('idPuesto', puesto);

    const data = await api('/api/empleados?' + params.toString());
    $('empleadosTableBody').innerHTML = data.items.length
      ? data.items.map((e) => `<tr>
          <td>${esc(e.numeroEmpleado)}</td>
          <td>${esc(e.nombreCompleto)}</td>
          <td>${esc(e.puesto)}</td>
          <td>${esc(e.area)}</td>
          <td>${esc(dateOnly(e.fechaIngreso))}</td>
          <td>${esc(e.estatus)}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ver-emp="${e.idEmpleado}">Expediente</button>
            <button type="button" class="btn ghost small" data-edit-emp="${e.idEmpleado}">Editar</button>
          </td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin empleados para los filtros actuales.</td></tr>';

    $('empleadosCount').textContent = `${data.totalCount} registro(s)`;
    $('empPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('empPrev').disabled = data.pageNumber <= 1;
    $('empNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('empleadosMessage', '');
  } catch (error) { setApiError('empleadosMessage', error); }
}

function resetEmpleadoForm() {
  $('empForm').reset();
  $('empId').value = '';
  $('empFormTitle').textContent = 'Nuevo empleado';
  setMessage('empFormMessage', '');
}

async function editarEmpleado(id) {
  try {
    const d = await api('/api/empleados/' + id);
    const e = d.empleado;
    $('empId').value = e.idEmpleado;
    $('empPuesto').value = String(e.idPuesto);
    $('empJefe').value = e.idEmpleadoJefe ? String(e.idEmpleadoJefe) : '';
    $('empNumero').value = e.numeroEmpleado;
    $('empNombre').value = e.nombre;
    $('empApP').value = e.apellidoPaterno;
    $('empApM').value = e.apellidoMaterno || '';
    $('empCurp').value = e.curp;
    $('empRfc').value = e.rfc;
    $('empNss').value = e.nss;
    $('empNacimiento').value = dateOnly(e.fechaNacimiento);
    $('empIngreso').value = dateOnly(e.fechaIngreso);
    $('empSalario').value = e.salarioDiario;
    $('empCorreo').value = e.correoInstitucional || '';
    $('empTelefono').value = e.telefonoMovil || '';
    $('empEstatus').value = e.estatus;
    $('empFormTitle').textContent = `Editar ${e.nombreCompleto}`;
    $('empForm').classList.remove('hidden');
    $('empForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
  } catch (error) { setApiError('empleadosMessage', error); }
}

async function verEmpleado(id) {
  try {
    const d = await api('/api/empleados/' + id);
    const e = d.empleado;
    state.empleadoActual = id;
    $('empDetail').classList.remove('hidden');
    $('empDetailTitle').textContent = `${e.nombreCompleto} · ${e.numeroEmpleado}`;
    $('empDetailInfo').textContent =
      `${e.puesto} · ${e.area} · Ingreso ${dateOnly(e.fechaIngreso)} · ${e.estatus}` +
      (e.correoInstitucional ? ` · ${e.correoInstitucional}` : '');

    $('empEspBody').innerHTML = d.especialidades.length
      ? d.especialidades.map((x) => `<tr><td>${esc(x.nombreEspecialidad)}</td><td>${esc(x.sistemaVehicular)}</td>
          <td>${esc(x.nivelDominio)}</td><td>${x.aniosExperiencia}</td>
          <td><button type="button" class="btn ghost small" data-del-esp="${x.idEspecialidad}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin especialidades registradas.</td></tr>';

    $('empCertBody').innerHTML = d.certificaciones.length
      ? d.certificaciones.map((x) => `<tr><td>${esc(x.nombreCertificacion)}</td><td>${esc(x.entidadEmisora)}</td>
          <td>${esc(x.folio || '—')}</td><td>${esc(dateOnly(x.fechaEmision))}</td><td>${esc(dateOnly(x.fechaVencimiento))}</td>
          <td><button type="button" class="btn ghost small" data-del-cert="${x.idCertificacion}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin certificaciones registradas.</td></tr>';

    $('empHorarioBody').innerHTML = d.horarios.length
      ? d.horarios.map((x) => `<tr><td>${x.diaSemana}</td><td>${esc(x.nombreTurno)}</td>
          <td>${esc(String(x.horaInicio).slice(0, 5))}–${esc(String(x.horaFin).slice(0, 5))}</td>
          <td>${esc(dateOnly(x.fechaInicioVigencia))} a ${esc(dateOnly(x.fechaFinVigencia))}</td>
          <td><button type="button" class="btn ghost small" data-del-horario="${x.idHorarioEmpleado}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin horarios registrados.</td></tr>';

    $('empAsistBody').innerHTML = d.asistencias.length
      ? d.asistencias.map((x) => `<tr><td>${esc(dateOnly(x.fecha))}</td>
          <td>${esc(x.horaEntrada ? String(x.horaEntrada).slice(0, 5) : '—')}</td>
          <td>${esc(x.horaSalida ? String(x.horaSalida).slice(0, 5) : '—')}</td>
          <td>${x.minutosRetardo}</td><td>${esc(x.estatus)}</td><td>${esc(x.observaciones || '—')}</td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin asistencias registradas.</td></tr>';

    $('empVacBody').innerHTML = d.vacaciones.length
      ? d.vacaciones.map((x) => `<tr><td>${esc(x.tipoAusencia)}</td>
          <td>${esc(dateOnly(x.fechaInicio))} a ${esc(dateOnly(x.fechaFin))}</td>
          <td>${x.diasHabiles}</td><td>${esc(x.estatus)}</td><td>${esc(x.nombreAutoriza || '—')}</td>
          <td class="row-actions">
            ${x.estatus === 'solicitada' ? `
              <button type="button" class="btn ghost small" data-vac-estatus="aprobada" data-vac-id="${x.idVacacion}">Aprobar</button>
              <button type="button" class="btn ghost small" data-vac-estatus="rechazada" data-vac-id="${x.idVacacion}">Rechazar</button>
              <button type="button" class="btn ghost small" data-vac-estatus="cancelada" data-vac-id="${x.idVacacion}">Cancelar</button>` : '—'}
          </td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin solicitudes de ausencia.</td></tr>';

    setMessage('empEspMessage', '');
    setMessage('empCertMessage', '');
    setMessage('empHorarioMessage', '');
    setMessage('empAsistMessage', '');
    setMessage('empVacMessage', '');
  } catch (error) { setApiError('empleadosMessage', error); }
}

$('empSearchBtn').addEventListener('click', () => { state.empleadosPage = 1; loadEmpleados(); });
$('empPrev').addEventListener('click', () => { if (state.empleadosPage > 1) { state.empleadosPage--; loadEmpleados(); } });
$('empNext').addEventListener('click', () => { state.empleadosPage++; loadEmpleados(); });
$('empNewBtn').addEventListener('click', () => {
  resetEmpleadoForm();
  $('empForm').classList.remove('hidden');
  $('empForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
});
$('empCancelBtn').addEventListener('click', () => {
  $('empForm').classList.add('hidden');
  resetEmpleadoForm();
});
$('empDetailClose').addEventListener('click', () => $('empDetail').classList.add('hidden'));

$('empleadosTableBody').addEventListener('click', (event) => {
  const ver = event.target.closest('button[data-ver-emp]');
  if (ver) return verEmpleado(Number(ver.dataset.verEmp));
  const editar = event.target.closest('button[data-edit-emp]');
  if (editar) return editarEmpleado(Number(editar.dataset.editEmp));
});

$('empForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const id = $('empId').value;
  const body = {
    idPuesto: Number($('empPuesto').value),
    idEmpleadoJefe: $('empJefe').value ? Number($('empJefe').value) : null,
    numeroEmpleado: $('empNumero').value.trim(),
    nombre: $('empNombre').value.trim(),
    apellidoPaterno: $('empApP').value.trim(),
    apellidoMaterno: $('empApM').value.trim() || null,
    curp: $('empCurp').value.trim(),
    rfc: $('empRfc').value.trim(),
    nss: $('empNss').value.trim(),
    fechaNacimiento: $('empNacimiento').value,
    fechaIngreso: $('empIngreso').value,
    salarioDiario: Number($('empSalario').value),
    correoInstitucional: $('empCorreo').value.trim() || null,
    telefonoMovil: $('empTelefono').value.trim() || null,
    estatus: $('empEstatus').value
  };
  try {
    setMessage('empFormMessage', 'Guardando empleado…');
    const empleado = id
      ? await api('/api/empleados/' + id, { method: 'PUT', body: JSON.stringify(body) })
      : await api('/api/empleados', { method: 'POST', body: JSON.stringify(body) });

    if (body.estatus === 'baja') {
      await api(`/api/empleados/${empleado.idEmpleado}/estatus`, {
        method: 'PATCH',
        body: JSON.stringify({ estatus: 'baja', fechaBaja: new Date().toISOString().slice(0, 10) })
      });
    }

    setMessage('empFormMessage', 'Empleado guardado.', 'ok');
    $('empForm').classList.add('hidden');
    resetEmpleadoForm();
    await Promise.all([loadEmpleados(), loadEmpleadosCatalogos()]);
    await verEmpleado(empleado.idEmpleado);
  } catch (error) { setApiError('empFormMessage', error); }
});

$('empEspAddBtn').addEventListener('click', async () => {
  if (!state.empleadoActual) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/especialidades`, {
      method: 'POST',
      body: JSON.stringify({
        idEspecialidad: Number($('empEspSelect').value),
        nivelDominio: $('empEspNivel').value,
        aniosExperiencia: Number($('empEspAnios').value)
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empEspMessage', 'Especialidad registrada.', 'ok');
  } catch (error) { setApiError('empEspMessage', error); }
});

$('empEspBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-esp]');
  if (!btn || !state.empleadoActual) return;
  if (!window.confirm('¿Quitar esta especialidad del empleado?')) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/especialidades/${btn.dataset.delEsp}`, { method: 'DELETE' });
    await verEmpleado(state.empleadoActual);
  } catch (error) { setApiError('empEspMessage', error); }
});

$('empCertAddBtn').addEventListener('click', async () => {
  if (!state.empleadoActual) return;
  if (!$('empCertNombre').value.trim() || !$('empCertEntidad').value.trim() || !$('empCertEmision').value) {
    setMessage('empCertMessage', 'Nombre, entidad emisora y fecha de emisión son obligatorios.', 'error');
    return;
  }
  try {
    await api(`/api/empleados/${state.empleadoActual}/certificaciones`, {
      method: 'POST',
      body: JSON.stringify({
        idEspecialidad: $('empCertEsp').value ? Number($('empCertEsp').value) : null,
        nombreCertificacion: $('empCertNombre').value.trim(),
        entidadEmisora: $('empCertEntidad').value.trim(),
        folio: $('empCertFolio').value.trim() || null,
        fechaEmision: $('empCertEmision').value || null,
        fechaVencimiento: $('empCertVencimiento').value || null,
        archivoUrl: $('empCertUrl').value.trim() || null
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empCertMessage', 'Certificación registrada.', 'ok');
  } catch (error) { setApiError('empCertMessage', error); }
});

$('empCertBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-cert]');
  if (!btn || !state.empleadoActual) return;
  if (!window.confirm('¿Quitar esta certificación?')) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/certificaciones/${btn.dataset.delCert}`, { method: 'DELETE' });
    await verEmpleado(state.empleadoActual);
  } catch (error) { setApiError('empCertMessage', error); }
});

$('empHorarioAddBtn').addEventListener('click', async () => {
  if (!state.empleadoActual) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/horarios`, {
      method: 'POST',
      body: JSON.stringify({
        idTurno: Number($('empHorarioTurno').value),
        diaSemana: Number($('empHorarioDia').value),
        fechaInicioVigencia: $('empHorarioInicio').value,
        fechaFinVigencia: $('empHorarioFin').value || null
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empHorarioMessage', 'Horario registrado.', 'ok');
  } catch (error) { setApiError('empHorarioMessage', error); }
});

$('empHorarioBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-del-horario]');
  if (!btn || !state.empleadoActual) return;
  if (!window.confirm('¿Quitar este horario?')) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/horarios/${btn.dataset.delHorario}`, { method: 'DELETE' });
    await verEmpleado(state.empleadoActual);
  } catch (error) { setApiError('empHorarioMessage', error); }
});

$('empAsistSaveBtn').addEventListener('click', async () => {
  if (!state.empleadoActual) return;
  try {
    await api(`/api/empleados/${state.empleadoActual}/asistencias`, {
      method: 'POST',
      body: JSON.stringify({
        fecha: $('empAsistFecha').value,
        horaEntrada: $('empAsistEntrada').value || null,
        horaSalida: $('empAsistSalida').value || null,
        minutosRetardo: Number($('empAsistRetardo').value || 0),
        estatus: $('empAsistEstatus').value,
        observaciones: $('empAsistObs').value.trim() || null
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empAsistMessage', 'Asistencia registrada o actualizada.', 'ok');
  } catch (error) { setApiError('empAsistMessage', error); }
});

$('empVacAddBtn').addEventListener('click', async () => {
  if (!state.empleadoActual) return;
  if (!$('empVacInicio').value || !$('empVacFin').value) {
    setMessage('empVacMessage', 'Las fechas de inicio y fin son obligatorias.', 'error');
    return;
  }
  try {
    await api(`/api/empleados/${state.empleadoActual}/vacaciones`, {
      method: 'POST',
      body: JSON.stringify({
        idEmpleadoAutoriza: $('empVacAutoriza').value ? Number($('empVacAutoriza').value) : null,
        tipoAusencia: $('empVacTipo').value,
        fechaInicio: $('empVacInicio').value,
        fechaFin: $('empVacFin').value,
        diasHabiles: Number($('empVacDias').value),
        motivo: $('empVacMotivo').value.trim() || null
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empVacMessage', 'Solicitud registrada.', 'ok');
  } catch (error) { setApiError('empVacMessage', error); }
});

$('empVacBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-vac-estatus]');
  if (!btn || !state.empleadoActual) return;
  const estatus = btn.dataset.vacEstatus;
  const autoriza = $('empVacAutoriza').value;
  if (estatus === 'aprobada' && !autoriza) {
    setMessage('empVacMessage', 'Seleccione quién autoriza antes de aprobar.', 'error');
    return;
  }
  try {
    await api(`/api/empleados/${state.empleadoActual}/vacaciones/${btn.dataset.vacId}/estatus`, {
      method: 'PATCH',
      body: JSON.stringify({
        estatus,
        idEmpleadoAutoriza: autoriza ? Number(autoriza) : null
      })
    });
    await verEmpleado(state.empleadoActual);
    setMessage('empVacMessage', 'Estatus de la solicitud actualizado.', 'ok');
  } catch (error) { setApiError('empVacMessage', error); }
});

$('catPuestoAddBtn').addEventListener('click', async () => {
  try {
    await api('/api/empleados/catalogos/puestos', {
      method: 'POST',
      body: JSON.stringify({
        nombrePuesto: $('catPuestoNombre').value.trim(),
        area: $('catPuestoArea').value,
        salarioDiarioMinimo: Number($('catPuestoMin').value || 0),
        salarioDiarioMaximo: Number($('catPuestoMax').value || 0),
        requiereCertificacion: $('catPuestoCert').checked
      })
    });
    setMessage('catPuestoMessage', 'Puesto agregado.', 'ok');
    await loadEmpleadosCatalogos();
  } catch (error) { setApiError('catPuestoMessage', error); }
});

$('catEspAddBtn').addEventListener('click', async () => {
  try {
    await api('/api/empleados/catalogos/especialidades', {
      method: 'POST',
      body: JSON.stringify({
        nombreEspecialidad: $('catEspNombre').value.trim(),
        sistemaVehicular: $('catEspSistema').value.trim(),
        descripcion: $('catEspDesc').value.trim() || null
      })
    });
    setMessage('catEspMessage', 'Especialidad agregada.', 'ok');
    await loadEmpleadosCatalogos();
  } catch (error) { setApiError('catEspMessage', error); }
});

$('catTurnoAddBtn').addEventListener('click', async () => {
  try {
    await api('/api/empleados/catalogos/turnos', {
      method: 'POST',
      body: JSON.stringify({
        nombreTurno: $('catTurnoNombre').value.trim(),
        horaInicio: $('catTurnoInicio').value,
        horaFin: $('catTurnoFin').value,
        minutosDescanso: Number($('catTurnoDescanso').value || 0),
        activo: true
      })
    });
    setMessage('catTurnoMessage', 'Turno agregado.', 'ok');
    await loadEmpleadosCatalogos();
  } catch (error) { setApiError('catTurnoMessage', error); }
});

/* ------------------------------------------------------------------ */
/* Módulo 4: Diagnósticos y cotizaciones                               */
/* ------------------------------------------------------------------ */

function fmtDateTime(value) {
  return value ? String(value).replace('T', ' ').slice(0, 16) : '—';
}

async function loadModulo4Catalogos() {
  try {
    const [fallas, pruebas, unidades, impuestos, servicios, ordenes, empleados] = await Promise.all([
      api('/api/diagnosticos/catalogos/fallas'),
      api('/api/diagnosticos/catalogos/pruebas'),
      api('/api/diagnosticos/catalogos/unidades-medida'),
      api('/api/diagnosticos/catalogos/impuestos'),
      api('/api/diagnosticos/catalogos/servicios'),
      api('/api/ordenes?pageSize=100'),
      api('/api/empleados?pageSize=100')
    ]);

    state.fallasCatalogo = fallas;
    state.pruebasCatalogo = pruebas;
    state.unidadesCatalogo = unidades;
    state.impuestosCatalogo = impuestos;
    state.serviciosCatalogo = servicios;
    state.ordenesCatalogo = ordenes.items;
    state.empleadosCatalogo = empleados.items;

    const ordenOptions = ordenes.items.map((o) => ({ value: o.idOrdenTrabajo, text: `${o.folioOrden} · ${o.vin}` }));
    fillSelect($('diagOrdenFilter'), ordenOptions, true);
    fillSelect($('diagOrden'), ordenOptions, false);
    fillSelect($('cotOrdenFilter'), ordenOptions, true);
    fillSelect($('cotOrden'), ordenOptions, false);

    const empleadoOptions = empleados.items.map((e) => ({ value: e.idEmpleado, text: `${e.numeroEmpleado} · ${e.nombreCompleto}` }));
    fillSelect($('diagTecnico'), empleadoOptions, false);
    fillSelect($('diagObsEmpleado'), empleadoOptions, false);
    fillSelect($('cotElabora'), empleadoOptions, false);

    fillSelect($('diagFallaSelect'), fallas.map((f) => ({ value: f.idFalla, text: `${f.codigoFalla} · ${f.nombreFalla}` })), false);
    fillSelect($('diagPruebaSelect'), pruebas.map((p) => ({ value: p.idPruebaDiagnostico, text: `${p.codigoPrueba} · ${p.nombrePrueba}` })), false);
    fillSelect($('diagUnidad'), unidades.map((u) => ({ value: u.idUnidadMedida, text: u.nombreUnidad })), true);
    fillSelect($('cotLineaServicio'), servicios.map((s) => ({ value: s.idServicio, text: `${s.nombreServicio} · ${money(s.precioBase)}` })), true);
    fillSelect($('cotLineaImpuesto'), impuestos.filter((i) => i.activo).map((i) => ({ value: i.idImpuesto, text: `${i.nombreImpuesto} (${i.tasa})` })), false);
  } catch { /* Los catálogos no bloquean el resto de la aplicación. */ }
}

async function loadDiagnosticos() {
  try {
    const params = new URLSearchParams({ pageNumber: state.diagnosticosPage, pageSize: 10 });
    if ($('diagOrdenFilter').value) params.set('idOrdenTrabajo', $('diagOrdenFilter').value);
    if ($('diagEstatusFilter').value) params.set('estatus', $('diagEstatusFilter').value);

    const data = await api('/api/diagnosticos?' + params.toString());
    $('diagTableBody').innerHTML = data.items.length
      ? data.items.map((d) => `<tr>
          <td>${esc(d.folioOrden)}</td>
          <td>${esc(d.nombreTecnico)}</td>
          <td>${esc(fmtDateTime(d.fechaHoraInicio))}</td>
          <td>${esc(fmtDateTime(d.fechaHoraFin))}</td>
          <td>${esc(d.estatus)}</td>
          <td>${d.totalFallas}</td>
          <td>${d.totalResultados}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ver-diag="${d.idDiagnostico}">Expediente</button>
            <button type="button" class="btn ghost small" data-edit-diag="${d.idDiagnostico}">Editar</button>
          </td></tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin diagnósticos para los filtros actuales.</td></tr>';

    $('diagCount').textContent = `${data.totalCount} registro(s)`;
    $('diagPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('diagPrev').disabled = data.pageNumber <= 1;
    $('diagNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('diagMessage', '');
  } catch (error) { setApiError('diagMessage', error); }
}

function resetDiagForm() {
  $('diagForm').reset();
  $('diagId').value = '';
  $('diagFormTitle').textContent = 'Nuevo diagnóstico';
  $('diagOrden').disabled = false;
  $('diagTecnico').disabled = false;
  setMessage('diagFormMessage', '');
}

async function editarDiagnostico(id) {
  try {
    const d = await api('/api/diagnosticos/' + id);
    const x = d.diagnostico;
    $('diagId').value = x.idDiagnostico;
    $('diagOrden').value = String(x.idOrdenTrabajo);
    $('diagTecnico').value = String(x.idEmpleadoTecnico);
    $('diagOrden').disabled = true;
    $('diagTecnico').disabled = true;
    $('diagSintoma').value = x.sintomaConfirmado;
    $('diagRequiere').checked = x.requiereReparacion;
    $('diagConclusion').value = x.conclusion || '';
    $('diagFin').value = x.fechaHoraFin ? String(x.fechaHoraFin).slice(0, 16) : '';
    $('diagFormTitle').textContent = `Editar diagnóstico de ${x.folioOrden}`;
    $('diagForm').classList.remove('hidden');
    $('diagForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
  } catch (error) { setApiError('diagMessage', error); }
}

async function verDiagnostico(id) {
  try {
    const d = await api('/api/diagnosticos/' + id);
    const x = d.diagnostico;
    state.diagnosticoActual = id;
    $('diagDetail').classList.remove('hidden');
    $('diagDetailTitle').textContent = `Diagnóstico · ${x.folioOrden}`;
    $('diagDetailInfo').textContent =
      `${x.nombreTecnico} · Inicio ${fmtDateTime(x.fechaHoraInicio)} · ${x.estatus}` +
      (x.conclusion ? ` · ${x.conclusion}` : '');
    $('diagEstatus').value = x.estatus;
    $('diagEstatusConclusion').value = x.conclusion || '';

    $('diagFallasBody').innerHTML = d.fallas.length
      ? d.fallas.map((f) => `<tr><td>${esc(f.codigoFalla)}</td><td>${esc(f.nombreFalla)}</td>
          <td>${esc(f.sistemaAfectado)}</td><td>${esc(f.severidad)}</td><td>${f.prioridadReparacion}</td>
          <td>${f.confirmada ? 'Sí' : 'No'}</td>
          <td><button type="button" class="btn ghost small" data-del-falla="${f.idDiagnosticoFalla}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="7" class="empty">Sin fallas registradas.</td></tr>';

    $('diagResultadosBody').innerHTML = d.resultados.length
      ? d.resultados.map((r) => `<tr><td>${esc(r.nombrePrueba)}</td><td>${esc(r.parametroMedido)}</td>
          <td>${r.valorMedido ?? '—'} ${esc(r.nombreUnidad || '')}</td>
          <td>${r.rangoMinimo ?? '—'} a ${r.rangoMaximo ?? '—'}</td>
          <td>${r.dentroDeRango === null ? '—' : (r.dentroDeRango ? 'Sí' : 'No')}</td>
          <td><button type="button" class="btn ghost small" data-del-resultado="${r.idResultadoPrueba}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin resultados de prueba.</td></tr>';

    $('diagObservacionesBody').innerHTML = d.observaciones.length
      ? d.observaciones.map((o) => `<tr><td>${esc(fmtDateTime(o.fechaRegistro))}</td><td>${esc(o.tipoObservacion)}</td>
          <td>${esc(o.nombreEmpleado)}</td><td>${esc(o.texto)}</td><td>${o.visibleCliente ? 'Sí' : 'No'}</td>
          <td><button type="button" class="btn ghost small" data-del-observacion="${o.idObservacionDiagnostico}">Quitar</button></td></tr>`).join('')
      : '<tr><td colspan="6" class="empty">Sin observaciones registradas.</td></tr>';

    $('diagCotizacionesBody').innerHTML = d.cotizaciones.length
      ? d.cotizaciones.map((c) => `<tr><td>${esc(c.folioCotizacion)}</td><td>${esc(c.estatus)}</td>
          <td>${c.ultimaVersion ?? '—'}</td><td>${c.totalUltimaVersion === null ? '—' : money(c.totalUltimaVersion)}</td>
          <td><button type="button" class="btn ghost small" data-open-cot="${c.idCotizacion}">Abrir</button></td></tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin cotizaciones vinculadas.</td></tr>';

    ['diagEstatusMessage', 'diagFallaMessage', 'diagResultadoMessage', 'diagObservacionMessage']
      .forEach((key) => setMessage(key, ''));
  } catch (error) { setApiError('diagMessage', error); }
}

$('diagSearchBtn').addEventListener('click', () => { state.diagnosticosPage = 1; loadDiagnosticos(); });
$('diagPrev').addEventListener('click', () => { if (state.diagnosticosPage > 1) { state.diagnosticosPage--; loadDiagnosticos(); } });
$('diagNext').addEventListener('click', () => { state.diagnosticosPage++; loadDiagnosticos(); });
$('diagNewBtn').addEventListener('click', () => {
  resetDiagForm();
  $('diagForm').classList.remove('hidden');
  $('diagForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
});
$('diagCancelBtn').addEventListener('click', () => {
  $('diagForm').classList.add('hidden');
  resetDiagForm();
});
$('diagDetailClose').addEventListener('click', () => $('diagDetail').classList.add('hidden'));

$('diagTableBody').addEventListener('click', (event) => {
  const ver = event.target.closest('button[data-ver-diag]');
  if (ver) return verDiagnostico(Number(ver.dataset.verDiag));
  const editar = event.target.closest('button[data-edit-diag]');
  if (editar) return editarDiagnostico(Number(editar.dataset.editDiag));
});

$('diagForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const id = $('diagId').value;
  try {
    setMessage('diagFormMessage', 'Guardando diagnóstico…');
    let guardado;
    if (id) {
      guardado = await api('/api/diagnosticos/' + id, {
        method: 'PUT',
        body: JSON.stringify({
          sintomaConfirmado: $('diagSintoma').value.trim(),
          conclusion: $('diagConclusion').value.trim() || null,
          requiereReparacion: $('diagRequiere').checked,
          fechaHoraFin: $('diagFin').value || null
        })
      });
    } else {
      guardado = await api('/api/diagnosticos', {
        method: 'POST',
        body: JSON.stringify({
          idOrdenTrabajo: Number($('diagOrden').value),
          idEmpleadoTecnico: Number($('diagTecnico').value),
          sintomaConfirmado: $('diagSintoma').value.trim(),
          requiereReparacion: $('diagRequiere').checked
        })
      });
    }
    setMessage('diagFormMessage', 'Diagnóstico guardado.', 'ok');
    $('diagForm').classList.add('hidden');
    resetDiagForm();
    await loadDiagnosticos();
    await verDiagnostico(guardado.idDiagnostico);
  } catch (error) { setApiError('diagFormMessage', error); }
});

$('diagEstatusBtn').addEventListener('click', async () => {
  if (!state.diagnosticoActual) return;
  try {
    await api(`/api/diagnosticos/${state.diagnosticoActual}/estatus`, {
      method: 'PATCH',
      body: JSON.stringify({
        estatus: $('diagEstatus').value,
        conclusion: $('diagEstatusConclusion').value.trim() || null
      })
    });
    await verDiagnostico(state.diagnosticoActual);
    setMessage('diagEstatusMessage', 'Estatus actualizado.', 'ok');
  } catch (error) { setApiError('diagEstatusMessage', error); }
});

$('diagFallaAddBtn').addEventListener('click', async () => {
  if (!state.diagnosticoActual) return;
  try {
    await api(`/api/diagnosticos/${state.diagnosticoActual}/fallas`, {
      method: 'POST',
      body: JSON.stringify({
        idFalla: Number($('diagFallaSelect').value),
        causaProbable: $('diagFallaCausa').value.trim() || null,
        confirmada: $('diagFallaConfirmada').checked,
        prioridadReparacion: Number($('diagFallaPrioridad').value || 3)
      })
    });
    await verDiagnostico(state.diagnosticoActual);
    setMessage('diagFallaMessage', 'Falla agregada.', 'ok');
  } catch (error) { setApiError('diagFallaMessage', error); }
});

$('diagResultadoAddBtn').addEventListener('click', async () => {
  if (!state.diagnosticoActual) return;
  const numero = (id) => ($(id).value === '' ? null : Number($(id).value));
  try {
    await api(`/api/diagnosticos/${state.diagnosticoActual}/resultados`, {
      method: 'POST',
      body: JSON.stringify({
        idPruebaDiagnostico: Number($('diagPruebaSelect').value),
        idUnidadMedida: $('diagUnidad').value ? Number($('diagUnidad').value) : null,
        parametroMedido: $('diagParametro').value.trim(),
        valorMedido: numero('diagValor'),
        rangoMinimo: numero('diagMin'),
        rangoMaximo: numero('diagMax'),
        observacion: $('diagObs').value.trim() || null
      })
    });
    await verDiagnostico(state.diagnosticoActual);
    setMessage('diagResultadoMessage', 'Resultado agregado.', 'ok');
  } catch (error) { setApiError('diagResultadoMessage', error); }
});

$('diagObservacionAddBtn').addEventListener('click', async () => {
  if (!state.diagnosticoActual) return;
  try {
    await api(`/api/diagnosticos/${state.diagnosticoActual}/observaciones`, {
      method: 'POST',
      body: JSON.stringify({
        idEmpleado: Number($('diagObsEmpleado').value),
        tipoObservacion: $('diagObsTipo').value,
        texto: $('diagObsTexto').value.trim(),
        visibleCliente: $('diagObsVisible').checked
      })
    });
    await verDiagnostico(state.diagnosticoActual);
    setMessage('diagObservacionMessage', 'Observación agregada.', 'ok');
  } catch (error) { setApiError('diagObservacionMessage', error); }
});

$('diagDetail').addEventListener('click', async (event) => {
  if (!state.diagnosticoActual) return;
  const falla = event.target.closest('button[data-del-falla]');
  if (falla) {
    if (!window.confirm('¿Quitar esta falla del diagnóstico?')) return;
    try {
      await api(`/api/diagnosticos/${state.diagnosticoActual}/fallas/${falla.dataset.delFalla}`, { method: 'DELETE' });
      await verDiagnostico(state.diagnosticoActual);
    } catch (error) { setApiError('diagFallaMessage', error); }
    return;
  }

  const resultado = event.target.closest('button[data-del-resultado]');
  if (resultado) {
    if (!window.confirm('¿Quitar este resultado de prueba?')) return;
    try {
      await api(`/api/diagnosticos/${state.diagnosticoActual}/resultados/${resultado.dataset.delResultado}`, { method: 'DELETE' });
      await verDiagnostico(state.diagnosticoActual);
    } catch (error) { setApiError('diagResultadoMessage', error); }
    return;
  }

  const observacion = event.target.closest('button[data-del-observacion]');
  if (observacion) {
    if (!window.confirm('¿Quitar esta observación?')) return;
    try {
      await api(`/api/diagnosticos/${state.diagnosticoActual}/observaciones/${observacion.dataset.delObservacion}`, { method: 'DELETE' });
      await verDiagnostico(state.diagnosticoActual);
    } catch (error) { setApiError('diagObservacionMessage', error); }
    return;
  }

  const cotizacion = event.target.closest('button[data-open-cot]');
  if (cotizacion) {
    navigateTo('cotizaciones');
    await verCotizacion(Number(cotizacion.dataset.openCot));
  }
});

$('catFallaAddBtn').addEventListener('click', async () => {
  try {
    await api('/api/diagnosticos/catalogos/fallas', {
      method: 'POST',
      body: JSON.stringify({
        codigoFalla: $('catFallaCodigo').value.trim(),
        nombreFalla: $('catFallaNombre').value.trim(),
        sistemaAfectado: $('catFallaSistema').value,
        severidad: $('catFallaSeveridad').value,
        esCodigoDtc: $('catFallaDtc').checked,
        descripcion: $('catFallaDesc').value.trim() || null
      })
    });
    setMessage('catFallaMessage', 'Falla agregada al catálogo.', 'ok');
    await loadModulo4Catalogos();
  } catch (error) { setApiError('catFallaMessage', error); }
});

$('catPruebaAddBtn').addEventListener('click', async () => {
  try {
    await api('/api/diagnosticos/catalogos/pruebas', {
      method: 'POST',
      body: JSON.stringify({
        codigoPrueba: $('catPruebaCodigo').value.trim(),
        nombrePrueba: $('catPruebaNombre').value.trim(),
        sistemaVehicular: $('catPruebaSistema').value.trim(),
        equipoRequerido: $('catPruebaEquipo').value.trim() || null,
        duracionEstimadaMin: Number($('catPruebaDuracion').value || 30),
        activo: true
      })
    });
    setMessage('catPruebaMessage', 'Prueba agregada al catálogo.', 'ok');
    await loadModulo4Catalogos();
  } catch (error) { setApiError('catPruebaMessage', error); }
});

async function loadCotizaciones() {
  try {
    const params = new URLSearchParams({ pageNumber: state.cotizacionesPage, pageSize: 10 });
    if ($('cotOrdenFilter').value) params.set('idOrdenTrabajo', $('cotOrdenFilter').value);
    if ($('cotEstatusFilter').value) params.set('estatus', $('cotEstatusFilter').value);

    const data = await api('/api/cotizaciones?' + params.toString());
    $('cotTableBody').innerHTML = data.items.length
      ? data.items.map((c) => `<tr>
          <td>${esc(c.folioCotizacion)}</td>
          <td>${esc(c.folioOrden)}</td>
          <td>${esc(c.nombreElabora)}</td>
          <td>${esc(c.estatus)}</td>
          <td>${c.ultimaVersion ?? '—'}</td>
          <td>${c.totalUltimaVersion === null ? '—' : money(c.totalUltimaVersion)}</td>
          <td>${esc(dateOnly(c.vigenciaUltimaVersion))}</td>
          <td><button type="button" class="btn ghost small" data-ver-cot="${c.idCotizacion}">Detalle</button></td>
        </tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin cotizaciones para los filtros actuales.</td></tr>';

    $('cotCount').textContent = `${data.totalCount} registro(s)`;
    $('cotPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('cotPrev').disabled = data.pageNumber <= 1;
    $('cotNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('cotMessage', '');
  } catch (error) { setApiError('cotMessage', error); }
}

async function loadDiagnosticosDeOrden(idOrden) {
  try {
    if (!idOrden) {
      $('cotDiagnostico').innerHTML = '<option value="">Sin diagnóstico</option>';
      return;
    }
    const data = await api(`/api/diagnosticos?idOrdenTrabajo=${idOrden}&pageSize=100`);
    $('cotDiagnostico').innerHTML = '<option value="">Sin diagnóstico</option>' +
      data.items.map((d) => `<option value="${d.idDiagnostico}">${esc(`${d.idDiagnostico} · ${d.estatus} · ${d.sintomaConfirmado.slice(0, 40)}`)}</option>`).join('');
  } catch { /* El diagnóstico es opcional. */ }
}

async function verCotizacion(id) {
  try {
    const d = await api('/api/cotizaciones/' + id);
    const c = d.cotizacion;
    state.cotizacionActual = id;
    $('cotDetail').classList.remove('hidden');
    $('cotDetailTitle').textContent = `Cotización ${c.folioCotizacion}`;
    $('cotDetailInfo').textContent =
      `${c.folioOrden} · ${c.nombreElabora} · ${c.estatus}` +
      (c.notas ? ` · ${c.notas}` : '');
    $('cotEstatus').value = c.estatus;

    $('cotVersiones').innerHTML = d.versiones.length
      ? d.versiones.map((v) => {
          const lineas = v.detalles.length
            ? v.detalles.map((l) => `<tr><td>${esc(l.nombreServicio || l.nombreRefaccion || '—')}</td>
                <td>${esc(l.descripcionConcepto || '—')}</td><td>${l.cantidad}</td>
                <td>${money(l.precioUnitario)}</td><td>${l.descuentoPct}</td>
                <td>${esc(l.nombreImpuesto)}</td><td>${money(l.importeImpuesto)}</td>
                <td>${money(l.importe - l.importeDescuento + l.importeImpuesto)}</td></tr>`).join('')
            : '<tr><td colspan="8" class="empty">Sin conceptos.</td></tr>';
          const autorizaciones = v.autorizaciones.length
            ? v.autorizaciones.map((a) => `${esc(a.decision)} · ${esc(a.nombreQuienAutoriza)} · ${esc(a.medio)} · ${esc(fmtDateTime(a.fechaDecision))}`).join('<br>')
            : 'Sin autorización registrada.';
          return `<div class="panel">
            <div class="section-head">
              <div><h4>Versión ${v.numeroVersion}</h4>
                <p class="muted">Vigencia ${esc(dateOnly(v.fechaVigencia))}${v.motivoVersion ? ` · ${esc(v.motivoVersion)}` : ''}</p></div>
              <span class="badge neutral">${money(v.total)}</span>
            </div>
            <div class="table-wrap">
              <table class="data-table">
                <thead><tr><th>Concepto</th><th>Descripción</th><th>Cantidad</th><th>Precio</th><th>Desc. %</th><th>Impuesto</th><th>IVA</th><th>Importe</th></tr></thead>
                <tbody>${lineas}</tbody>
              </table>
            </div>
            <p class="muted">Subtotal ${money(v.subtotal)} · Descuento ${money(v.descuento)} · Impuestos ${money(v.impuestosTotal)} · <strong>Total ${money(v.total)}</strong></p>
            <p class="muted">${autorizaciones}</p>
          </div>`;
        }).join('')
      : '<p class="muted">Sin versiones registradas. Agregue conceptos y guarde la primera versión.</p>';

    $('cotAutorizaVersion').innerHTML = d.versiones.length
      ? d.versiones.map((v) => `<option value="${v.idVersionCotizacion}">Versión ${v.numeroVersion} · ${money(v.total)}</option>`).join('')
      : '<option value="">Sin versiones</option>';

    state.cotLineas = [];
    renderCotLineas();
    setMessage('cotEstatusMessage', '');
    setMessage('cotVersionMessage', '');
    setMessage('cotAutorizaMessage', '');
  } catch (error) { setApiError('cotMessage', error); }
}

function renderCotLineas() {
  $('cotLineasBody').innerHTML = state.cotLineas.length
    ? state.cotLineas.map((l, index) => {
        const bruto = l.cantidad * l.precioUnitario;
        const importe = bruto * (1 - l.descuentoPct / 100);
        return `<tr><td>${esc(l.servicioNombre || '—')}</td><td>${esc(l.descripcion || '—')}</td>
          <td>${esc(l.impuestoNombre)}</td><td>${l.cantidad}</td><td>${money(l.precioUnitario)}</td>
          <td>${l.descuentoPct}</td><td>${money(importe)}</td>
          <td><button type="button" class="btn ghost small" data-del-linea="${index}">Quitar</button></td></tr>`;
      }).join('')
    : '<tr><td colspan="8" class="empty">Sin conceptos agregados.</td></tr>';
}

$('cotSearchBtn').addEventListener('click', () => { state.cotizacionesPage = 1; loadCotizaciones(); });
$('cotPrev').addEventListener('click', () => { if (state.cotizacionesPage > 1) { state.cotizacionesPage--; loadCotizaciones(); } });
$('cotNext').addEventListener('click', () => { state.cotizacionesPage++; loadCotizaciones(); });
$('cotNewBtn').addEventListener('click', () => {
  $('cotForm').reset();
  setMessage('cotFormMessage', '');
  $('cotForm').classList.remove('hidden');
  $('cotForm').scrollIntoView({ behavior: 'smooth', block: 'start' });
});
$('cotCancelBtn').addEventListener('click', () => $('cotForm').classList.add('hidden'));
$('cotDetailClose').addEventListener('click', () => $('cotDetail').classList.add('hidden'));

$('cotTableBody').addEventListener('click', (event) => {
  const ver = event.target.closest('button[data-ver-cot]');
  if (ver) return verCotizacion(Number(ver.dataset.verCot));
});

$('cotOrden').addEventListener('change', () => loadDiagnosticosDeOrden($('cotOrden').value));

$('cotForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  try {
    setMessage('cotFormMessage', 'Creando cotización…');
    const creada = await api('/api/cotizaciones', {
      method: 'POST',
      body: JSON.stringify({
        idOrdenTrabajo: Number($('cotOrden').value),
        idDiagnostico: $('cotDiagnostico').value ? Number($('cotDiagnostico').value) : null,
        idEmpleadoElabora: Number($('cotElabora').value),
        notas: $('cotNotas').value.trim() || null
      })
    });
    setMessage('cotFormMessage', 'Cotización creada.', 'ok');
    $('cotForm').classList.add('hidden');
    await loadCotizaciones();
    await verCotizacion(creada.idCotizacion);
  } catch (error) { setApiError('cotFormMessage', error); }
});

$('cotEstatusBtn').addEventListener('click', async () => {
  if (!state.cotizacionActual) return;
  try {
    await api(`/api/cotizaciones/${state.cotizacionActual}/estatus`, {
      method: 'PATCH',
      body: JSON.stringify({ estatus: $('cotEstatus').value })
    });
    await verCotizacion(state.cotizacionActual);
    await loadCotizaciones();
    setMessage('cotEstatusMessage', 'Estatus actualizado.', 'ok');
  } catch (error) { setApiError('cotEstatusMessage', error); }
});

$('cotLineaServicio').addEventListener('change', () => {
  const servicio = state.serviciosCatalogo.find((s) => String(s.idServicio) === $('cotLineaServicio').value);
  if (!servicio) return;
  if (!$('cotLineaDesc').value.trim()) $('cotLineaDesc').value = servicio.nombreServicio;
  if (!$('cotLineaPrecio').value || Number($('cotLineaPrecio').value) === 0) $('cotLineaPrecio').value = servicio.precioBase;
  if (servicio.idImpuesto) $('cotLineaImpuesto').value = String(servicio.idImpuesto);
});

$('cotLineaAddBtn').addEventListener('click', () => {
  const servicioId = $('cotLineaServicio').value;
  const servicio = state.serviciosCatalogo.find((s) => String(s.idServicio) === servicioId);
  const impuesto = state.impuestosCatalogo.find((i) => String(i.idImpuesto) === $('cotLineaImpuesto').value);
  const cantidad = Number($('cotLineaCantidad').value || 0);
  const precio = Number($('cotLineaPrecio').value || 0);
  const descuento = Number($('cotLineaDescuento').value || 0);

  if (!impuesto) { setMessage('cotLineaMessage', 'Seleccione un impuesto.', 'error'); return; }
  if (cantidad <= 0) { setMessage('cotLineaMessage', 'La cantidad debe ser mayor que cero.', 'error'); return; }
  if (precio < 0) { setMessage('cotLineaMessage', 'El precio no puede ser negativo.', 'error'); return; }
  if (descuento < 0 || descuento > 100) { setMessage('cotLineaMessage', 'El descuento debe estar entre 0 y 100.', 'error'); return; }
  if (!servicio && !$('cotLineaDesc').value.trim()) {
    setMessage('cotLineaMessage', 'Seleccione un servicio o escriba una descripción.', 'error');
    return;
  }

  state.cotLineas.push({
    idServicio: servicio ? servicio.idServicio : null,
    idRefaccion: null,
    idImpuesto: impuesto.idImpuesto,
    impuestoNombre: impuesto.nombreImpuesto,
    servicioNombre: servicio ? servicio.nombreServicio : '',
    descripcion: $('cotLineaDesc').value.trim(),
    cantidad,
    precioUnitario: precio,
    descuentoPct: descuento
  });
  renderCotLineas();
  setMessage('cotLineaMessage', 'Concepto agregado.', 'ok');
});

$('cotLineasBody').addEventListener('click', (event) => {
  const btn = event.target.closest('button[data-del-linea]');
  if (!btn) return;
  state.cotLineas.splice(Number(btn.dataset.delLinea), 1);
  renderCotLineas();
});

$('cotVersionAddBtn').addEventListener('click', async () => {
  if (!state.cotizacionActual) return;
  if (!state.cotLineas.length) {
    setMessage('cotVersionMessage', 'Agregue al menos un concepto.', 'error');
    return;
  }
  if (!$('cotVersionVigencia').value) {
    setMessage('cotVersionMessage', 'La fecha de vigencia es obligatoria.', 'error');
    return;
  }
  try {
    await api(`/api/cotizaciones/${state.cotizacionActual}/versiones`, {
      method: 'POST',
      body: JSON.stringify({
        motivoVersion: $('cotVersionMotivo').value.trim() || null,
        fechaVigencia: $('cotVersionVigencia').value,
        detalles: state.cotLineas.map((l) => ({
          idServicio: l.idServicio,
          idRefaccion: l.idRefaccion,
          idImpuesto: l.idImpuesto,
          descripcionConcepto: l.descripcion || null,
          cantidad: l.cantidad,
          precioUnitario: l.precioUnitario,
          descuentoPct: l.descuentoPct
        }))
      })
    });
    state.cotLineas = [];
    $('cotVersionMotivo').value = '';
    await verCotizacion(state.cotizacionActual);
    await loadCotizaciones();
    setMessage('cotVersionMessage', 'Versión guardada.', 'ok');
  } catch (error) { setApiError('cotVersionMessage', error); }
});

$('cotAutorizaBtn').addEventListener('click', async () => {
  if (!state.cotizacionActual) return;
  const idVersion = $('cotAutorizaVersion').value;
  if (!idVersion) { setMessage('cotAutorizaMessage', 'No hay versiones para autorizar.', 'error'); return; }
  if (!$('cotAutorizaNombre').value.trim()) {
    setMessage('cotAutorizaMessage', 'El nombre de quien autoriza es obligatorio.', 'error');
    return;
  }
  try {
    await api(`/api/cotizaciones/${state.cotizacionActual}/versiones/${idVersion}/autorizaciones`, {
      method: 'POST',
      body: JSON.stringify({
        decision: $('cotAutorizaDecision').value,
        alcanceAprobado: $('cotAutorizaAlcance').value.trim() || null,
        nombreQuienAutoriza: $('cotAutorizaNombre').value.trim(),
        medio: $('cotAutorizaMedio').value,
        comentario: $('cotAutorizaComentario').value.trim() || null
      })
    });
    await verCotizacion(state.cotizacionActual);
    await loadCotizaciones();
    setMessage('cotAutorizaMessage', 'Autorización registrada.', 'ok');
  } catch (error) { setApiError('cotAutorizaMessage', error); }
});

/* ------------------------------------------------------------------ */
/* Etapa 3: Citas, recepciones y órdenes de trabajo                    */
/* ------------------------------------------------------------------ */

function formatDateTime(value) {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? String(value) : date.toLocaleString('es-MX');
}

function optionList(items, valueKey, textKey, emptyLabel) {
  const head = emptyLabel ? `<option value="">${esc(emptyLabel)}</option>` : '';
  return head + items.map((item) =>
    `<option value="${esc(item[valueKey])}">${esc(item[textKey])}</option>`).join('');
}

function navigateTo(section) {
  const button = document.querySelector(`.nav-item[data-section="${section}"]`);
  if (button) button.click();
}

async function loadEtapa3Catalogos() {
  try {
    const [asesores, servicios, empleados, estados, usuarios, sinOrden, vehiculos, clientes, citas] =
      await Promise.all([
        api('/api/citas/catalogos/asesores'),
        api('/api/citas/catalogos/servicios'),
        api('/api/recepciones/catalogos/empleados'),
        api('/api/ordenes/catalogos/estados'),
        api('/api/ordenes/catalogos/usuarios'),
        api('/api/ordenes/catalogos/recepciones-sin-orden'),
        api('/api/vehiculos?pageSize=100'),
        api('/api/clientes?pageSize=100'),
        api('/api/citas?pageSize=100')
      ]);

    state.asesoresCatalogo = asesores;
    state.serviciosCatalogo = servicios;
    state.empleadosCatalogo = empleados;
    state.estadosCatalogo = estados;
    state.usuariosCatalogo = usuarios;
    state.vehiculosCatalogo = vehiculos.items;
    state.clientesCatalogo = clientes.items;
    state.citasActivas = citas.items.filter((c) => c.estatus === 'programada' || c.estatus === 'confirmada');

    const asesorOptions = asesores.map((a) => ({ value: a.idEmpleado, text: a.nombreCompleto }));
    const clienteOptions = clientes.items.map((c) => ({ value: c.idCliente, text: c.nombreRazonSocial }));
    const vehiculoOptions = vehiculos.items.map((v) => ({
      value: v.idVehiculo,
      text: `${v.vin} · ${v.marca} ${v.modelo}${v.placas ? ' · ' + v.placas : ''}`
    }));

    fillSelect($('citaCliente'), clienteOptions, false);
    fillSelect($('recepcionCliente'), clienteOptions, false);
    fillSelect($('citaVehiculo'), vehiculoOptions, false);
    fillSelect($('recepcionVehiculo'), vehiculoOptions, false);
    fillSelect($('citaAsesor'), asesorOptions, false);
    fillSelect($('citaAsesorFilter'), asesorOptions, true);
    fillSelect($('ordenAsesor'), asesorOptions, false);
    fillSelect($('recepcionEmpleado'), empleados.map((e) => ({ value: e.idEmpleado, text: e.nombreCompleto })), false);
    fillSelect($('ordenAsignarEmpleado'), empleados.map((e) => ({ value: e.idEmpleado, text: e.nombreCompleto })), false);
    fillSelect($('ordenUsuario'), usuarios.map((u) => ({ value: u.idUsuario, text: u.nombreUsuario })), false);
    fillSelect($('ordenUsuarioCambio'), usuarios.map((u) => ({ value: u.idUsuario, text: u.nombreUsuario })), false);
    fillSelect($('ordenEstadoFilter'), estados.map((e) => ({ value: e.idEstadoOrden, text: e.nombreEstado })), true);
    fillSelect($('ordenEstadoSelect'), estados.map((e) => ({ value: e.idEstadoOrden, text: `${e.nombreEstado}${e.esFinal ? ' (final)' : ''}` })), false);
    fillSelect($('citaServicios'), servicios.map((s) => ({ value: s.idServicio, text: `${s.codigoServicio} · ${s.nombreServicio}` })), false);

    $('recepcionCita').innerHTML = '<option value="">Sin cita</option>' + state.citasActivas.map((c) =>
      `<option value="${c.idCita}">${esc(formatDateTime(c.fechaHoraProgramada))} · ${esc(c.nombreCliente)} · ${esc(c.vin)}</option>`).join('');

    $('ordenRecepcion').innerHTML = sinOrden.length
      ? sinOrden.map((r) => `<option value="${r.idRecepcion}">${esc(r.folioRecepcion)} · ${esc(r.nombreCliente)} · ${esc(r.vin)}</option>`).join('')
      : '<option value="">Sin recepciones abiertas pendientes de orden</option>';
  } catch { /* Los catálogos no deben bloquear el arranque. */ }
}

async function loadCitas() {
  try {
    const params = new URLSearchParams({ pageNumber: state.citasPage, pageSize: 10 });
    const texto = $('citaSearch').value.trim();
    const estatus = $('citaEstatusFilter').value;
    const asesor = $('citaAsesorFilter').value;
    if (texto) params.set('texto', texto);
    if (estatus) params.set('estatus', estatus);
    if (asesor) params.set('idAsesor', asesor);

    const data = await api('/api/citas?' + params.toString());
    $('citasTableBody').innerHTML = data.items.length
      ? data.items.map((c) => `<tr>
          <td>${esc(formatDateTime(c.fechaHoraProgramada))}</td>
          <td>${esc(c.nombreCliente)}</td>
          <td>${esc(c.vin)}${c.placas ? ' · ' + esc(c.placas) : ''}</td>
          <td>${esc(c.nombreAsesor || 'Sin asignar')}</td>
          <td>${c.duracionEstimadaMin} min</td>
          <td>${esc(c.canal)}</td>
          <td>${esc(c.estatus)}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-ver-cita="${c.idCita}">Ver</button>
          </td></tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin citas para los filtros actuales.</td></tr>';

    $('citasCount').textContent = `${data.totalCount} registro(s)`;
    $('citasPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('citasPrev').disabled = data.pageNumber <= 1;
    $('citasNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('citasMessage', '');
  } catch (error) { setApiError('citasMessage', error); }
}

async function verCita(id) {
  try {
    const d = await api('/api/citas/' + id);
    state.citaActual = id;
    $('citaDetail').classList.remove('hidden');
    $('citaDetailTitle').textContent = `Cita #${d.cita.idCita}`;
    $('citaDetailInfo').textContent =
      `${formatDateTime(d.cita.fechaHoraProgramada)} · ${d.cita.duracionEstimadaMin} min · ${d.cita.nombreCliente} · ${d.cita.vin} · ${d.cita.estatus}`;

    $('citaDetailServiciosBody').innerHTML = d.servicios.length
      ? d.servicios.map((s) => `<tr><td>${esc(s.nombreServicio)}</td><td>${esc(s.codigoServicio)}</td>
          <td>${money(s.precioBase)}</td><td>${esc(s.observaciones || '—')}</td></tr>`).join('')
      : '<tr><td colspan="4" class="empty">Sin servicios asociados.</td></tr>';

    $('citaDetailRecepcion').textContent = d.recepcion
      ? `Recepción ${d.recepcion.folioRecepcion} · ${formatDateTime(d.recepcion.fechaHoraRecepcion)} · ${d.recepcion.estatus}`
      : 'Sin recepción asociada.';

    const cerrada = ['cancelada', 'atendida', 'no_asistio'].includes(d.cita.estatus);
    document.querySelectorAll('[data-cita-estatus]').forEach((b) => { b.disabled = cerrada; });
    $('citaConvertirBtn').disabled = cerrada || !!d.recepcion;
    setMessage('citaDetailMessage', '');
  } catch (error) { setApiError('citaDetailMessage', error); }
}

$('citaSearchBtn').addEventListener('click', () => { state.citasPage = 1; loadCitas(); });
$('citasPrev').addEventListener('click', () => { if (state.citasPage > 1) { state.citasPage--; loadCitas(); } });
$('citasNext').addEventListener('click', () => { state.citasPage++; loadCitas(); });
$('citaDetailClose').addEventListener('click', () => $('citaDetail').classList.add('hidden'));
$('citaClearBtn').addEventListener('click', () => {
  $('citaForm').reset();
  setMessage('citaFormMessage', '');
});

$('citasTableBody').addEventListener('click', (event) => {
  const btn = event.target.closest('button[data-ver-cita]');
  if (btn) verCita(Number(btn.dataset.verCita));
});

$('citaForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const servicios = Array.from($('citaServicios').selectedOptions).map((o) => Number(o.value));
  const body = {
    idCliente: Number($('citaCliente').value),
    idVehiculo: Number($('citaVehiculo').value),
    idEmpleadoAsesor: $('citaAsesor').value ? Number($('citaAsesor').value) : null,
    fechaHoraProgramada: $('citaFecha').value ? $('citaFecha').value + ':00' : null,
    duracionEstimadaMin: Number($('citaDuracion').value),
    canal: $('citaCanal').value,
    motivoVisita: $('citaMotivo').value.trim(),
    idServicios: servicios
  };
  try {
    setMessage('citaFormMessage', 'Registrando cita…');
    const cita = await api('/api/citas', { method: 'POST', body: JSON.stringify(body) });
    setMessage('citaFormMessage', `Cita #${cita.idCita} registrada.`, 'ok');
    $('citaForm').reset();
    state.citasPage = 1;
    await Promise.all([loadCitas(), loadEtapa3Catalogos()]);
  } catch (error) { setApiError('citaFormMessage', error); }
});

document.querySelectorAll('[data-cita-estatus]').forEach((button) => {
  button.addEventListener('click', async () => {
    if (!state.citaActual) return;
    const estatus = button.dataset.citaEstatus;
    let motivo = null;
    if (estatus === 'cancelada') {
      motivo = window.prompt('Motivo de cancelación:');
      if (!motivo || !motivo.trim()) return;
    } else if (!window.confirm(`¿Cambiar la cita a "${estatus}"?`)) {
      return;
    }
    try {
      await api(`/api/citas/${state.citaActual}/estatus`, {
        method: 'PATCH',
        body: JSON.stringify({ estatus, motivoCancelacion: motivo })
      });
      await Promise.all([verCita(state.citaActual), loadCitas(), loadEtapa3Catalogos()]);
      setMessage('citaDetailMessage', 'Estatus actualizado.', 'ok');
    } catch (error) { setApiError('citaDetailMessage', error); }
  });
});

$('citaConvertirBtn').addEventListener('click', async () => {
  if (!state.citaActual) return;
  try {
    const d = await api('/api/citas/' + state.citaActual);
    await loadEtapa3Catalogos();
    navigateTo('recepciones');
    $('recepcionCita').value = String(d.cita.idCita);
    $('recepcionCliente').value = String(d.cita.idCliente);
    $('recepcionVehiculo').value = String(d.cita.idVehiculo);
    $('recepcionMotivo').value = d.cita.motivoVisita;
    setMessage('recepcionFormMessage', 'Datos de la cita precargados. Complete la recepción.', 'ok');
  } catch (error) { setApiError('citaDetailMessage', error); }
});

async function loadRecepciones() {
  try {
    const params = new URLSearchParams({ pageNumber: state.recepcionesPage, pageSize: 10 });
    const texto = $('recepcionSearch').value.trim();
    const estatus = $('recepcionEstatusFilter').value;
    if (texto) params.set('texto', texto);
    if (estatus) params.set('estatus', estatus);

    const data = await api('/api/recepciones?' + params.toString());
    $('recepcionesTableBody').innerHTML = data.items.length
      ? data.items.map((r) => `<tr>
          <td>${esc(r.folioRecepcion)}</td>
          <td>${esc(formatDateTime(r.fechaHoraRecepcion))}</td>
          <td>${esc(r.nombreCliente)}</td>
          <td>${esc(r.vin)}</td>
          <td>${esc(r.nombreEmpleado)}</td>
          <td>${esc(r.nivelCombustible)}</td>
          <td>${esc(r.estatus)}</td>
          <td class="row-actions">
            <button type="button" class="btn ghost small" data-crear-orden="${r.idRecepcion}" ${r.estatus !== 'abierta' ? 'disabled' : ''}>Crear orden</button>
          </td></tr>`).join('')
      : '<tr><td colspan="8" class="empty">Sin recepciones para los filtros actuales.</td></tr>';

    $('recepcionesCount').textContent = `${data.totalCount} registro(s)`;
    $('recepcionesPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('recepcionesPrev').disabled = data.pageNumber <= 1;
    $('recepcionesNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('recepcionesMessage', '');
  } catch (error) { setApiError('recepcionesMessage', error); }
}

$('recepcionSearchBtn').addEventListener('click', () => { state.recepcionesPage = 1; loadRecepciones(); });
$('recepcionesPrev').addEventListener('click', () => { if (state.recepcionesPage > 1) { state.recepcionesPage--; loadRecepciones(); } });
$('recepcionesNext').addEventListener('click', () => { state.recepcionesPage++; loadRecepciones(); });

$('recepcionCita').addEventListener('change', () => {
  const cita = state.citasActivas.find((c) => String(c.idCita) === $('recepcionCita').value);
  if (!cita) return;
  $('recepcionCliente').value = String(cita.idCliente);
  $('recepcionVehiculo').value = String(cita.idVehiculo);
  $('recepcionMotivo').value = cita.motivoVisita;
});

$('recepcionForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const body = {
    idCita: $('recepcionCita').value ? Number($('recepcionCita').value) : null,
    idCliente: Number($('recepcionCliente').value),
    idVehiculo: Number($('recepcionVehiculo').value),
    idEmpleadoRecepciona: Number($('recepcionEmpleado').value),
    nivelCombustible: $('recepcionNivel').value,
    motivoIngreso: $('recepcionMotivo').value.trim(),
    objetosPersonales: $('recepcionObjetos').value.trim() || null,
    kilometraje: $('recepcionKm').value ? Number($('recepcionKm').value) : null,
    fechaKilometraje: $('recepcionFechaKm').value ? $('recepcionFechaKm').value + ':00' : null
  };
  try {
    setMessage('recepcionFormMessage', 'Registrando recepción…');
    const recepcion = await api('/api/recepciones', { method: 'POST', body: JSON.stringify(body) });
    setMessage('recepcionFormMessage', `Recepción ${recepcion.folioRecepcion} registrada.`, 'ok');
    $('recepcionForm').reset();
    $('recepcionCita').value = '';
    state.recepcionesPage = 1;
    await Promise.all([loadRecepciones(), loadEtapa3Catalogos(), loadCitas()]);
  } catch (error) { setApiError('recepcionFormMessage', error); }
});

$('recepcionesTableBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-crear-orden]');
  if (!btn || btn.disabled) return;
  await loadEtapa3Catalogos();
  navigateTo('ordenes');
  $('ordenRecepcion').value = String(btn.dataset.crearOrden);
  if ($('ordenRecepcion').value !== String(btn.dataset.crearOrden)) {
    setMessage('ordenFormMessage', 'La recepción ya tiene una orden o no está abierta.', 'error');
  }
});

async function loadOrdenes() {
  try {
    const params = new URLSearchParams({ pageNumber: state.ordenesPage, pageSize: 10 });
    const texto = $('ordenSearch').value.trim();
    const estado = $('ordenEstadoFilter').value;
    const prioridad = $('ordenPrioridadFilter').value;
    if (texto) params.set('texto', texto);
    if (estado) params.set('idEstadoOrden', estado);
    if (prioridad) params.set('prioridad', prioridad);

    const data = await api('/api/ordenes?' + params.toString());
    $('ordenesTableBody').innerHTML = data.items.length
      ? data.items.map((o) => `<tr>
          <td>${esc(o.folioOrden)}</td>
          <td>${esc(o.folioRecepcion)}</td>
          <td>${esc(o.nombreCliente)}</td>
          <td>${esc(o.vin)}</td>
          <td>${esc(o.nombreEstado)}</td>
          <td>${esc(o.prioridad)}</td>
          <td>${esc(formatDateTime(o.fechaApertura))}</td>
          <td>${esc(o.fechaPromesaEntrega ? formatDateTime(o.fechaPromesaEntrega) : '—')}</td>
          <td class="row-actions"><button type="button" class="btn ghost small" data-ver-orden="${o.idOrdenTrabajo}">Ver</button></td>
        </tr>`).join('')
      : '<tr><td colspan="9" class="empty">Sin órdenes para los filtros actuales.</td></tr>';

    $('ordenesCount').textContent = `${data.totalCount} registro(s)`;
    $('ordenesPage').textContent = `Página ${data.pageNumber} de ${Math.max(1, data.totalPages)}`;
    $('ordenesPrev').disabled = data.pageNumber <= 1;
    $('ordenesNext').disabled = data.pageNumber >= data.totalPages;
    setMessage('ordenesMessage', '');
  } catch (error) { setApiError('ordenesMessage', error); }
}

async function verOrden(id) {
  try {
    const d = await api('/api/ordenes/' + id);
    state.ordenActual = id;
    $('ordenDetail').classList.remove('hidden');
    $('ordenDetailTitle').textContent = `Orden ${d.orden.folioOrden}`;
    $('ordenDetailInfo').textContent =
      `${d.orden.nombreCliente} · ${d.orden.vin} · ${d.orden.tipoOrden} · ${d.orden.prioridad} · ${d.orden.nombreEstado}`;

    $('ordenEstadoSelect').innerHTML = optionList(
      state.estadosCatalogo, 'idEstadoOrden', 'nombreEstado', null);
    $('ordenEstadoSelect').value = String(d.orden.idEstadoOrden);

    $('ordenAsignacionesBody').innerHTML = d.asignaciones.length
      ? d.asignaciones.map((a) => `<tr>
          <td>${esc(a.nombreEmpleado)}</td><td>${esc(a.rolAsignacion)}</td>
          <td>${esc(formatDateTime(a.fechaAsignacion))}</td>
          <td>${esc(a.fechaLiberacion ? formatDateTime(a.fechaLiberacion) : 'Activa')}</td>
          <td>${a.fechaLiberacion ? '' : `<button type="button" class="btn ghost small" data-liberar="${a.idAsignacionOrden}">Liberar</button>`}</td>
        </tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin asignaciones.</td></tr>';

    $('ordenHistorialBody').innerHTML = d.historialEstados.length
      ? d.historialEstados.map((h) => `<tr>
          <td>${esc(formatDateTime(h.fechaCambio))}</td>
          <td>${esc(h.claveEstadoAnterior || '—')}</td>
          <td>${esc(h.claveEstadoNuevo)}</td>
          <td>${esc(h.nombreUsuario)}</td>
          <td>${esc(h.comentario || '—')}</td>
        </tr>`).join('')
      : '<tr><td colspan="5" class="empty">Sin historial.</td></tr>';

    setMessage('ordenDetailMessage', '');
  } catch (error) { setApiError('ordenDetailMessage', error); }
}

$('ordenSearchBtn').addEventListener('click', () => { state.ordenesPage = 1; loadOrdenes(); });
$('ordenesPrev').addEventListener('click', () => { if (state.ordenesPage > 1) { state.ordenesPage--; loadOrdenes(); } });
$('ordenesNext').addEventListener('click', () => { state.ordenesPage++; loadOrdenes(); });
$('ordenDetailClose').addEventListener('click', () => $('ordenDetail').classList.add('hidden'));

$('ordenesTableBody').addEventListener('click', (event) => {
  const btn = event.target.closest('button[data-ver-orden]');
  if (btn) verOrden(Number(btn.dataset.verOrden));
});

$('ordenForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const body = {
    idRecepcion: Number($('ordenRecepcion').value),
    idEmpleadoAsesor: Number($('ordenAsesor').value),
    idUsuario: Number($('ordenUsuario').value),
    tipoOrden: $('ordenTipo').value,
    prioridad: $('ordenPrioridad').value,
    fechaPromesaEntrega: $('ordenPromesa').value ? $('ordenPromesa').value + ':00' : null,
    comentario: $('ordenComentario').value.trim() || null
  };
  try {
    setMessage('ordenFormMessage', 'Abriendo orden…');
    const orden = await api('/api/ordenes/desde-recepcion', { method: 'POST', body: JSON.stringify(body) });
    setMessage('ordenFormMessage', `Orden ${orden.folioOrden} abierta.`, 'ok');
    $('ordenForm').reset();
    state.ordenesPage = 1;
    await Promise.all([loadOrdenes(), loadEtapa3Catalogos(), loadRecepciones()]);
    await verOrden(orden.idOrdenTrabajo);
  } catch (error) { setApiError('ordenFormMessage', error); }
});

$('ordenCambiarEstadoBtn').addEventListener('click', async () => {
  if (!state.ordenActual) return;
  try {
    await api(`/api/ordenes/${state.ordenActual}/estado`, {
      method: 'PATCH',
      body: JSON.stringify({
        idEstadoOrden: Number($('ordenEstadoSelect').value),
        idUsuario: Number($('ordenUsuarioCambio').value),
        comentario: $('ordenComentarioCambio').value.trim() || null
      })
    });
    $('ordenComentarioCambio').value = '';
    await Promise.all([verOrden(state.ordenActual), loadOrdenes()]);
    setMessage('ordenDetailMessage', 'Estado actualizado e historial registrado.', 'ok');
  } catch (error) { setApiError('ordenDetailMessage', error); }
});

$('ordenAsignarBtn').addEventListener('click', async () => {
  if (!state.ordenActual) return;
  try {
    await api(`/api/ordenes/${state.ordenActual}/asignaciones`, {
      method: 'POST',
      body: JSON.stringify({
        idEmpleado: Number($('ordenAsignarEmpleado').value),
        rolAsignacion: $('ordenAsignarRol').value
      })
    });
    await verOrden(state.ordenActual);
    setMessage('ordenDetailMessage', 'Asignación registrada.', 'ok');
  } catch (error) { setApiError('ordenDetailMessage', error); }
});

$('ordenAsignacionesBody').addEventListener('click', async (event) => {
  const btn = event.target.closest('button[data-liberar]');
  if (!btn || !state.ordenActual) return;
  if (!window.confirm('¿Liberar esta asignación?')) return;
  try {
    await api(`/api/ordenes/${state.ordenActual}/asignaciones/${btn.dataset.liberar}`, { method: 'DELETE' });
    await verOrden(state.ordenActual);
    setMessage('ordenDetailMessage', 'Asignación liberada.', 'ok');
  } catch (error) { setApiError('ordenDetailMessage', error); }
});

(async () => {
  try {
    const user = await api('/api/auth/me');
    state.csrfToken = (await api('/api/auth/csrf')).requestToken;
    showApp(user);
    await Promise.all([loadDashboard(), loadConfig(), loadStatus(), loadCatalogos(), loadClientes(), loadVehiculos()]);
    await loadEtapa3Catalogos();
    await loadEmpleadosCatalogos();
    await loadModulo4Catalogos();
    await Promise.all([loadCitas(), loadRecepciones(), loadOrdenes(), loadEmpleados(), loadDiagnosticos(), loadCotizaciones()]);
    if (typeof window.initExtraModules === 'function') await window.initExtraModules();
  } catch { showLogin(); }
})();
