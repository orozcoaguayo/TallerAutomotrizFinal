using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Tests;

/// <summary>
/// Pruebas de integración reales contra la copia de pruebas TallerAutomotrizDB_Pruebas:
/// CSRF negativo, RBAC 403, bloqueo por intentos, revocación de sesión, Dashboard y flujo operativo completo.
/// </summary>
public sealed class NexaSoftFinalizacionTests : IClassFixture<ApiTestFixture>
{
    private readonly ApiTestFixture _fixture;

    public NexaSoftFinalizacionTests(ApiTestFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Mutacion_Autenticada_Sin_Token_Csrf_Devuelve_400()
    {
        using var client = _fixture.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            username = ApiTestFixture.AdminUser,
            password = ApiTestFixture.AdminPassword
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        // Mutación sin cabecera X-CSRF-TOKEN debe ser rechazada con 400.
        var noCsrf = await client.PostAsJsonAsync("/api/clientes", new
        {
            tipoPersona = "fisica",
            nombreRazonSocial = "Sin CSRF"
        });
        Assert.Equal(HttpStatusCode.BadRequest, noCsrf.StatusCode);
    }

    [Fact]
    public async Task Dashboard_Devuelve_Indicadores_Reales_Desde_SqlServer()
    {
        var response = await _fixture.Client.GetAsync("/api/dashboard");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<DashboardDto>();
        Assert.NotNull(dto);
        Assert.True(dto!.TotalClientes >= 0);
        Assert.True(dto.TotalVehiculos >= 0);
    }

    [Fact]
    public async Task Rbac_Restringe_Permisos_Bloquea_Por_Intentos_Y_Revoca_Sesion()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // 1. Obtener permiso clientes:leer
        var permisos = await _fixture.Client.GetFromJsonAsync<List<PermisoDto>>("/api/roles/permisos");
        Assert.NotNull(permisos);
        var permClientesLeer = permisos!.First(p => p.ClavePermiso == "clientes:leer");

        // 2. Crear rol limitado
        var roleResp = await _fixture.Client.PostAsJsonAsync("/api/roles", new
        {
            nombreRol = $"Consulta_{suffix}",
            descripcion = "Solo lectura de clientes",
            permisoIds = new[] { permClientesLeer.IdPermiso }
        });
        Assert.Equal(HttpStatusCode.Created, roleResp.StatusCode);
        var role = await roleResp.Content.ReadFromJsonAsync<RoleDto>();
        Assert.NotNull(role);

        // 3. Crear usuario con ese rol limitado
        var username = $"usr_{suffix}";
        const string pass = "ClaveSegura2026!";
        var userResp = await _fixture.Client.PostAsJsonAsync("/api/usuarios", new
        {
            nombreUsuario = username,
            correoElectronico = $"{username}@taller.local",
            password = pass,
            requiereCambioClave = false,
            roleIds = new[] { role!.IdRol }
        });
        Assert.Equal(HttpStatusCode.Created, userResp.StatusCode);
        var createdUser = await userResp.Content.ReadFromJsonAsync<UsuarioListDto>();
        Assert.NotNull(createdUser);

        // 4. Probar 5 intentos fallidos -> cuenta bloqueada (423)
        using var limitedClient = _fixture.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        for (var i = 0; i < 4; i++)
        {
            var bad = await limitedClient.PostAsJsonAsync("/api/auth/login", new { username, password = "WrongPassword1!" });
            Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
        }
        var locked = await limitedClient.PostAsJsonAsync("/api/auth/login", new { username, password = "WrongPassword1!" });
        Assert.Equal((HttpStatusCode)423, locked.StatusCode);

        // 5. Admin desbloquea al usuario
        var unlock = await _fixture.Client.PostAsync($"/api/usuarios/{createdUser!.IdUsuario}/desbloquear", null);
        Assert.Equal(HttpStatusCode.OK, unlock.StatusCode);

        // 6. Iniciar sesión con el usuario limitado
        var okLogin = await limitedClient.PostAsJsonAsync("/api/auth/login", new { username, password = pass });
        Assert.Equal(HttpStatusCode.OK, okLogin.StatusCode);

        // 7. Verificar RBAC: puede leer clientes (200), pero NO usuarios (403) ni auditoría (403)
        Assert.Equal(HttpStatusCode.OK, (await limitedClient.GetAsync("/api/clientes")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await limitedClient.GetAsync("/api/usuarios")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await limitedClient.GetAsync("/api/auditoria/accesos")).StatusCode);

        // 8. Admin revoca la sesión activa del usuario limitado -> siguiente petición devuelve 401
        var sesiones = await _fixture.Client.GetFromJsonAsync<JsonElement>($"/api/auditoria/sesiones?soloActivas=true&idUsuario={createdUser.IdUsuario}");
        var idSesion = sesiones.GetProperty("items")[0].GetProperty("idSesion").GetInt64();
        var revocar = await _fixture.Client.PostAsync($"/api/auditoria/sesiones/{idSesion}/revocar", null);
        Assert.Equal(HttpStatusCode.OK, revocar.StatusCode);

        var afterRevoke = await limitedClient.GetAsync("/api/clientes");
        Assert.Equal(HttpStatusCode.Unauthorized, afterRevoke.StatusCode);
    }

    [Fact]
    public async Task Flujo_Operativo_Completo_Y_Modulos_Nuevos_En_SqlServer()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        // 1. Crear Cliente
        var cliResp = await _fixture.Client.PostAsJsonAsync("/api/clientes", new
        {
            tipoPersona = "fisica",
            nombreRazonSocial = $"Cliente E2E {suffix}",
            apellidoPaterno = "Prueba",
            limiteCredito = 5000m,
            aceptaAvisoPrivacidad = true,
            fechaAceptacionAviso = DateTime.UtcNow.AddMinutes(-1)
        });
        Assert.Equal(HttpStatusCode.Created, cliResp.StatusCode);
        var cliente = await cliResp.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.NotNull(cliente);

        // 2. Crear Vehículo (usando modelo existente id=1)
        var vin = $"1HGBH41JXMN{suffix}"; // 17 chars sin I, O, Q
        vin = vin.Replace('I', '1').Replace('O', '0').Replace('Q', '9');
        var vehResp = await _fixture.Client.PostAsJsonAsync("/api/vehiculos", new
        {
            idModelo = 1,
            vin,
            placas = $"E2E{suffix[..4]}",
            anioModelo = 2022,
            color = "Plata"
        });
        Assert.Equal(HttpStatusCode.Created, vehResp.StatusCode);
        var vehiculo = await vehResp.Content.ReadFromJsonAsync<VehiculoDto>();
        Assert.NotNull(vehiculo);

        // 3. Recepción del vehículo
        var recResp = await _fixture.Client.PostAsJsonAsync("/api/recepciones", new
        {
            idVehiculo = vehiculo!.IdVehiculo,
            idCliente = cliente!.IdCliente,
            idEmpleadoRecepciona = 1,
            nivelCombustible = "1/2",
            motivoIngreso = "Servicio mayor E2E",
            kilometraje = 32000
        });
        Assert.Equal(HttpStatusCode.Created, recResp.StatusCode);
        var recepcion = await recResp.Content.ReadFromJsonAsync<RecepcionDto>();
        Assert.NotNull(recepcion);

        // 4. Orden de trabajo (sin enviar idUsuario confiable: el servidor usa el claim autenticado!)
        var otResp = await _fixture.Client.PostAsJsonAsync("/api/ordenes/desde-recepcion", new
        {
            idRecepcion = recepcion!.IdRecepcion,
            idEmpleadoAsesor = 1,
            idUsuario = 99999, // El controlador debe ignorar esto y usar el claim real
            tipoOrden = "preventivo",
            prioridad = "normal",
            comentario = "Apertura E2E"
        });
        Assert.Equal(HttpStatusCode.Created, otResp.StatusCode);
        var orden = await otResp.Content.ReadFromJsonAsync<OrdenTrabajoDto>();
        Assert.NotNull(orden);

        // 5. Reparaciones: agregar servicio, operación y prueba de calidad
        var osResp = await _fixture.Client.PostAsJsonAsync("/api/reparaciones/orden-servicios", new
        {
            idOrdenTrabajo = orden!.IdOrdenTrabajo,
            idServicio = 1,
            cantidad = 1m,
            precioAplicado = 1200m
        });
        Assert.Equal(HttpStatusCode.Created, osResp.StatusCode);
        var os = await osResp.Content.ReadFromJsonAsync<OrdenServicioDto>();
        Assert.NotNull(os);

        var opResp = await _fixture.Client.PostAsJsonAsync($"/api/reparaciones/orden-servicios/{os!.IdOrdenServicio}/operaciones", new
        {
            secuencia = 1,
            nombreOperacion = "Cambio de aceite y filtro",
            horasEstimadas = 1.5m
        });
        Assert.Equal(HttpStatusCode.Created, opResp.StatusCode);

        var calResp = await _fixture.Client.PostAsJsonAsync($"/api/reparaciones/ordenes/{orden.IdOrdenTrabajo}/pruebas-calidad", new
        {
            idEmpleadoCalidad = 1,
            tipoPrueba = "ruta",
            resultado = "aprobada",
            observaciones = "Sin ruidos ni fugas"
        });
        Assert.Equal(HttpStatusCode.Created, calResp.StatusCode);

        // 6. Proveedor, Refacción, Orden de Compra y Recepción de Mercancías (actualiza existencias atómicamente)
        var provResp = await _fixture.Client.PostAsJsonAsync("/api/compras/proveedores", new
        {
            razonSocial = $"Proveedor E2E {suffix} SA",
            rfc = $"E2E{suffix}123",
            tipoProveedor = "refacciones",
            diasCredito = 15,
            limiteCredito = 10000m
        });
        Assert.Equal(HttpStatusCode.Created, provResp.StatusCode);
        var prov = await provResp.Content.ReadFromJsonAsync<ProveedorDto>();

        var refResp = await _fixture.Client.PostAsJsonAsync("/api/inventario/refacciones", new
        {
            idCategoriaRefaccion = 1,
            idUnidadMedida = 1,
            idImpuesto = 1,
            sku = $"SKU-{suffix}",
            nombreRefaccion = $"Filtro E2E {suffix}",
            costoPromedio = 150m,
            precioVenta = 280m,
            stockMinimo = 2m,
            stockMaximo = 50m
        });
        Assert.Equal(HttpStatusCode.Created, refResp.StatusCode);
        var refaccion = await refResp.Content.ReadFromJsonAsync<RefaccionDto>();

        var ocResp = await _fixture.Client.PostAsJsonAsync("/api/compras/ordenes", new
        {
            idProveedor = prov!.IdProveedor,
            idEmpleadoCompra = 1,
            idAlmacenDestino = 1,
            condicionesPago = "Contado",
            moneda = "MXN",
            detalles = new[]
            {
                new { idRefaccion = refaccion!.IdRefaccion, idImpuesto = 1, cantidadOrdenada = 5m, costoUnitario = 150m, descuentoPct = 0m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, ocResp.StatusCode);
        var oc = await ocResp.Content.ReadFromJsonAsync<OrdenCompraDto>();

        var recOcResp = await _fixture.Client.PostAsJsonAsync("/api/compras/recepciones", new
        {
            idOrdenCompra = oc!.IdOrdenCompra,
            idEmpleadoRecibe = 1,
            folioRemision = $"REM-{suffix}",
            detalles = new[]
            {
                new { idDetalleOrdenCompra = oc.Detalles[0].IdDetalleOrdenCompra, idUbicacion = 1, cantidadRecibida = 5m, cantidadRechazada = 0m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, recOcResp.StatusCode);

        // Verificar que la existencia subió a 5 y luego hacer salida de 1 a la orden de trabajo -> queda 4
        var salResp = await _fixture.Client.PostAsJsonAsync("/api/inventario/movimientos", new
        {
            tipoMovimiento = "salida_orden",
            idEmpleadoResponsable = 1,
            idAlmacenOrigen = 1,
            idOrdenTrabajo = orden.IdOrdenTrabajo,
            observaciones = "Consumo en servicio E2E",
            detalles = new[]
            {
                new { idRefaccion = refaccion.IdRefaccion, idUbicacionOrigen = 1, cantidad = 1m, costoUnitario = 150m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, salResp.StatusCode);

        var refAfter = await _fixture.Client.GetFromJsonAsync<RefaccionDto>($"/api/inventario/refacciones/{refaccion.IdRefaccion}");
        Assert.Equal(4m, refAfter!.ExistenciaTotal);

        // 7. Facturación interna y Pago (usando turno de caja abierto o abriendo uno)
        var turnos = await _fixture.Client.GetFromJsonAsync<PagedResult<TurnoCajaDto>>("/api/finanzas/caja/turnos?estatus=abierto");
        int idTurno;
        if (turnos is { Items.Count: > 0 })
        {
            idTurno = turnos.Items[0].IdTurnoCaja;
        }
        else
        {
            var openTurno = await _fixture.Client.PostAsJsonAsync("/api/finanzas/caja/turnos", new
            {
                idCaja = 1,
                idEmpleadoCajero = 1,
                fondoInicial = 1000m
            });
            Assert.Equal(HttpStatusCode.Created, openTurno.StatusCode);
            idTurno = (await openTurno.Content.ReadFromJsonAsync<TurnoCajaDto>())!.IdTurnoCaja;
        }

        var facResp = await _fixture.Client.PostAsJsonAsync("/api/finanzas/facturas", new
        {
            idCliente = cliente.IdCliente,
            idOrdenTrabajo = orden.IdOrdenTrabajo,
            idEmpleadoEmite = 1,
            serie = "A",
            usoCfdi = "G03",
            metodoPagoSat = "PUE",
            moneda = "MXN",
            detalles = new[]
            {
                new { idUnidadMedida = 1, idImpuesto = 1, claveProdServSat = "78181500", descripcion = "Servicio mayor E2E", cantidad = 1m, precioUnitario = 1200m, descuento = 0m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, facResp.StatusCode);
        var factura = await facResp.Content.ReadFromJsonAsync<FacturaDto>();

        var pagoResp = await _fixture.Client.PostAsJsonAsync("/api/finanzas/pagos", new
        {
            idCliente = cliente.IdCliente,
            idOrdenTrabajo = orden.IdOrdenTrabajo,
            idFactura = factura!.IdFactura,
            idTurnoCaja = idTurno,
            tipoPago = "liquidacion",
            detalles = new[] { new { idMetodoPago = 1, monto = factura.Total } }
        });
        Assert.Equal(HttpStatusCode.Created, pagoResp.StatusCode);

        // 8. Garantía y Reclamación
        var garResp = await _fixture.Client.PostAsJsonAsync("/api/garantias", new
        {
            idOrdenTrabajo = orden.IdOrdenTrabajo,
            tipoGarantia = "mano_obra",
            fechaInicio = DateOnly.FromDateTime(DateTime.UtcNow),
            fechaVencimiento = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
            condiciones = "Garantía 90 días E2E"
        });
        Assert.Equal(HttpStatusCode.Created, garResp.StatusCode);

        // 9. Historial de servicio del vehículo y Reporte CSV
        var hist = await _fixture.Client.GetFromJsonAsync<HistorialServicioVehiculoDto>($"/api/reportes/historial-vehiculo/{vehiculo.IdVehiculo}");
        Assert.NotNull(hist);
        Assert.Contains(hist!.Ordenes, o => o.IdOrdenTrabajo == orden.IdOrdenTrabajo);

        var csvResp = await _fixture.Client.GetAsync("/api/reportes/ordenes/csv");
        Assert.Equal(HttpStatusCode.OK, csvResp.StatusCode);
        Assert.Contains("text/csv", csvResp.Content.Headers.ContentType?.MediaType);
    }
}
