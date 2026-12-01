using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;
using TallerAutomotriz.Infrastructure.Services;

namespace TallerAutomotriz.Tests;

/// <summary>
/// Pruebas de los servicios con el proveedor en memoria de EF Core.
/// Ninguna prueba conecta con la base de datos real ni ejecuta EnsureCreated/EnsureDeleted.
/// </summary>
public sealed class ModuloServiceTests
{
    private static TallerAutomotrizDbContext NewDb() => new(
        new DbContextOptionsBuilder<TallerAutomotrizDbContext>()
            .UseInMemoryDatabase($"taller-{Guid.NewGuid():N}")
            .Options);

    private static ClienteSaveRequest ClienteRequest(string rfc, string nombre) => new()
    {
        TipoPersona = "fisica",
        NombreRazonSocial = nombre,
        Rfc = rfc,
        LimiteCredito = 100
    };

    private static VehiculoSaveRequest VehiculoRequest(string vin) => new()
    {
        IdModelo = 1,
        Vin = vin,
        Placas = "ABC1234",
        AnioModelo = 2024,
        Color = "Rojo"
    };

    private static void SeedCatalogos(TallerAutomotrizDbContext db)
    {
        db.MarcasVehiculos.Add(new MarcasVehiculo
        {
            IdMarca = 1, NombreMarca = "Toyota", Activo = true
        });
        db.TiposVehiculos.Add(new TiposVehiculo
        {
            IdTipoVehiculo = 1, NombreTipo = "Auto"
        });
        db.ModelosVehiculos.Add(new ModelosVehiculo
        {
            IdModelo = 1,
            IdMarca = 1,
            IdTipoVehiculo = 1,
            NombreModelo = "Corolla",
            AnioInicio = 2020,
            TipoCombustible = "gasolina",
            Transmision = "automatica"
        });
        db.SaveChanges();
    }

    private static void SeedVehiculo(TallerAutomotrizDbContext db)
    {
        db.Vehiculos.Add(new Vehiculo
        {
            IdVehiculo = 1,
            IdModelo = 1,
            Vin = "1HGCM82633A004123",
            Placas = "ABC1234",
            AnioModelo = 2024,
            Color = "Rojo",
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
        db.SaveChanges();
    }

    // ------------------------- Clientes -------------------------

    [Fact]
    public async Task ClienteCreate_PersisteYNormalizaDatos()
    {
        using var db = NewDb();
        var service = new ClienteService(db);

        var result = await service.CreateAsync(
            ClienteRequest("rfc010101abc", "  Juan Pérez  "));

        Assert.Equal(ServiceStatus.Ok, result.Status);
        Assert.Equal("Juan Pérez", result.Data!.NombreRazonSocial);
        Assert.Equal("RFC010101ABC", result.Data.Rfc);
        Assert.Equal("fisica", result.Data.TipoPersona);
        Assert.True(result.Data.Activo);
        Assert.NotEqual(default, result.Data.FechaRegistro);
        Assert.Equal(1, await db.Clientes.CountAsync());
    }

    [Fact]
    public async Task ClienteCreate_RfcDuplicadoDevuelveConflict()
    {
        using var db = NewDb();
        var service = new ClienteService(db);

        await service.CreateAsync(ClienteRequest("RFC010101ABC", "Juan"));
        var duplicado = await service.CreateAsync(ClienteRequest("rfc010101abc", "María"));

        Assert.Equal(ServiceStatus.Conflict, duplicado.Status);
        Assert.Contains(duplicado.Errors, e => e.Contains("RFC"));
        Assert.Equal(1, await db.Clientes.CountAsync());
    }

    [Fact]
    public async Task ClienteList_FiltraYPagina()
    {
        using var db = NewDb();
        db.Clientes.AddRange(
            new Cliente
            {
                TipoPersona = "fisica", NombreRazonSocial = "Juan Pérez",
                Rfc = "RFC010101AAA", FechaRegistro = DateTime.UtcNow, Activo = true
            },
            new Cliente
            {
                TipoPersona = "fisica", NombreRazonSocial = "Juanita López",
                Rfc = "RFC010101BBB", FechaRegistro = DateTime.UtcNow, Activo = true
            },
            new Cliente
            {
                TipoPersona = "moral", NombreRazonSocial = "María SA",
                Rfc = "RFC010101CCC", FechaRegistro = DateTime.UtcNow, Activo = false
            });
        await db.SaveChangesAsync();

        var service = new ClienteService(db);
        var page = await service.ListAsync("Juan", true, "fisica", 1, 1);

        Assert.Equal(2, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal(1, page.PageNumber);
        Assert.All(page.Items, c => Assert.Equal("fisica", c.TipoPersona));
    }

    [Fact]
    public async Task ClienteGet_CalculaSaldoYDevuelveContactos()
    {
        using var db = NewDb();
        db.Clientes.Add(new Cliente
        {
            IdCliente = 1,
            TipoPersona = "fisica",
            NombreRazonSocial = "Juan Pérez",
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
        db.ContactosClientes.Add(new ContactosCliente
        {
            IdContactoCliente = 1,
            IdCliente = 1,
            TipoContacto = "correo",
            ValorContacto = "juan@test.mx",
            EsPrincipal = true,
            AceptaNotificaciones = false
        });
        db.Facturas.Add(new Factura
        {
            IdFactura = 1,
            IdCliente = 1,
            IdOrdenTrabajo = 1,
            IdEmpleadoEmite = 1,
            Serie = "A",
            Folio = 1,
            UsoCfdi = "G03",
            MetodoPagoSat = "PUE",
            Moneda = "MXN",
            Subtotal = 100,
            Descuento = 0,
            ImpuestosTrasladados = 0,
            Total = 100,
            Estatus = "emitida",
            FechaEmision = DateTime.UtcNow
        });
        db.Pagos.Add(new Pago
        {
            IdPago = 1,
            IdCliente = 1,
            IdOrdenTrabajo = 1,
            FolioRecibo = "R1",
            TipoPago = "efectivo",
            Estatus = "aplicado",
            FechaPago = DateTime.UtcNow
        });
        db.DetallePagos.Add(new DetallePago
        {
            IdDetallePago = 1,
            IdPago = 1,
            IdMetodoPago = 1,
            Monto = 40
        });
        await db.SaveChangesAsync();

        var detalle = await new ClienteService(db).GetAsync(1);

        Assert.NotNull(detalle);
        Assert.Equal(60, detalle!.SaldoCalculado);
        Assert.Single(detalle.Contactos);
        Assert.Equal("juan@test.mx", detalle.Contactos[0].ValorContacto);
    }

    [Fact]
    public async Task ClienteSetActivo_ActualizaColumnaExistente()
    {
        using var db = NewDb();
        db.Clientes.Add(new Cliente
        {
            IdCliente = 1,
            TipoPersona = "fisica",
            NombreRazonSocial = "Juan Pérez",
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
        await db.SaveChangesAsync();

        var result = await new ClienteService(db).SetActivoAsync(1, false);

        Assert.True(result.Success);
        Assert.False(await db.Clientes.Select(c => c.Activo).SingleAsync());
    }

    [Fact]
    public async Task ContactoPrincipal_AlCrearOtroDejaSoloUnoVigente()
    {
        using var db = NewDb();
        db.Clientes.Add(new Cliente
        {
            IdCliente = 1,
            TipoPersona = "fisica",
            NombreRazonSocial = "Juan Pérez",
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
        db.ContactosClientes.AddRange(
            new ContactosCliente
            {
                IdContactoCliente = 1, IdCliente = 1, TipoContacto = "telefono",
                ValorContacto = "1111111111", EsPrincipal = true, AceptaNotificaciones = false
            },
            new ContactosCliente
            {
                IdContactoCliente = 2, IdCliente = 1, TipoContacto = "movil",
                ValorContacto = "2222222222", EsPrincipal = false, AceptaNotificaciones = false
            });
        await db.SaveChangesAsync();

        var result = await new ClienteService(db).CreateContactoAsync(1, new ContactoClienteSaveRequest
        {
            TipoContacto = "correo",
            ValorContacto = "nuevo@test.mx",
            EsPrincipal = true,
            AceptaNotificaciones = true
        });

        Assert.True(result.Success);
        var contactos = await db.ContactosClientes.ToListAsync();
        Assert.Single(contactos.Where(c => c.EsPrincipal));
        Assert.Equal("nuevo@test.mx", contactos.Single(c => c.EsPrincipal).ValorContacto);
    }

    // ------------------------- Vehículos ------------------------

    [Fact]
    public async Task VehiculoCreate_DevuelveDatosCalculadosDelCatalogo()
    {
        using var db = NewDb();
        SeedCatalogos(db);

        var result = await new VehiculoService(db)
            .CreateAsync(VehiculoRequest("1HGCM82633A004123"));

        Assert.Equal(ServiceStatus.Ok, result.Status);
        Assert.Equal("Toyota", result.Data!.Marca);
        Assert.Equal("Corolla", result.Data.Modelo);
        Assert.Equal("Auto", result.Data.TipoVehiculo);
        Assert.True(result.Data.Activo);
        Assert.Equal(1, await db.Vehiculos.CountAsync());
    }

    [Fact]
    public async Task VehiculoCreate_VinDuplicadoDevuelveConflict()
    {
        using var db = NewDb();
        SeedCatalogos(db);
        var service = new VehiculoService(db);

        await service.CreateAsync(VehiculoRequest("1HGCM82633A004123"));
        var duplicado = await service.CreateAsync(VehiculoRequest("1HGCM82633A004123"));

        Assert.Equal(ServiceStatus.Conflict, duplicado.Status);
        Assert.Equal(1, await db.Vehiculos.CountAsync());
    }

    [Fact]
    public async Task CambioPropietario_CierraVigenteYRechazaFechaAnterior()
    {
        using var db = NewDb();
        SeedCatalogos(db);
        db.Clientes.AddRange(
            new Cliente
            {
                IdCliente = 1, TipoPersona = "fisica", NombreRazonSocial = "Vendedor",
                FechaRegistro = DateTime.UtcNow, Activo = true
            },
            new Cliente
            {
                IdCliente = 2, TipoPersona = "fisica", NombreRazonSocial = "Comprador",
                FechaRegistro = DateTime.UtcNow, Activo = true
            });
        SeedVehiculo(db);
        db.HistorialPropietarios.Add(new HistorialPropietario
        {
            IdHistorialPropietario = 1,
            IdVehiculo = 1,
            IdCliente = 1,
            FechaInicio = new DateOnly(2025, 1, 1),
            MotivoCambio = "alta_inicial"
        });
        await db.SaveChangesAsync();

        var service = new VehiculoService(db);
        var cambio = await service.CambiarPropietarioAsync(1, new CambioPropietarioRequest
        {
            IdCliente = 2,
            FechaInicio = new DateOnly(2026, 1, 1),
            MotivoCambio = "compra",
            DocumentoAcreditacion = "contrato"
        });

        Assert.Equal(ServiceStatus.Ok, cambio.Status);
        var anterior = await db.HistorialPropietarios.SingleAsync(h => h.IdHistorialPropietario == 1);
        Assert.Equal(new DateOnly(2025, 12, 31), anterior.FechaFin);
        Assert.Single(await db.HistorialPropietarios
            .Where(h => h.IdVehiculo == 1 && h.FechaFin == null)
            .ToListAsync());

        var anteriorAlVigente = await service.CambiarPropietarioAsync(1, new CambioPropietarioRequest
        {
            IdCliente = 1,
            FechaInicio = new DateOnly(2025, 6, 1),
            MotivoCambio = "compra"
        });
        Assert.Equal(ServiceStatus.Invalid, anteriorAlVigente.Status);
    }

    [Fact]
    public async Task Kilometraje_RegistraYDevuelveUltimaLectura()
    {
        using var db = NewDb();
        SeedCatalogos(db);
        SeedVehiculo(db);
        var service = new VehiculoService(db);
        var fecha = DateTime.UtcNow.AddDays(-1);

        var lectura = await service.RegistrarKilometrajeAsync(1, new KilometrajeSaveRequest
        {
            Kilometraje = 15000,
            FechaLectura = fecha,
            Fuente = "manual"
        });

        Assert.Equal(ServiceStatus.Ok, lectura.Status);
        var detalle = await service.GetAsync(1);
        Assert.NotNull(detalle);
        Assert.NotNull(detalle!.UltimoKilometraje);
        Assert.Equal(15000, detalle.UltimoKilometraje!.Kilometraje);

        var invalida = await service.RegistrarKilometrajeAsync(1, new KilometrajeSaveRequest
        {
            Kilometraje = -1,
            FechaLectura = fecha,
            Fuente = "manual"
        });
        Assert.Equal(ServiceStatus.Invalid, invalida.Status);
    }

    [Fact]
    public async Task Documento_RequiereUsuarioActivoDeLaBase()
    {
        using var db = NewDb();
        SeedCatalogos(db);
        SeedVehiculo(db);
        db.Usuarios.Add(new Usuario
        {
            IdUsuario = 1,
            NombreUsuario = "prueba",
            CorreoElectronico = "prueba@taller.mx",
            ContrasenaHash = "hash-de-prueba",
            AlgoritmoHash = "PBKDF2",
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var service = new VehiculoService(db);
        var sinUsuario = await service.CreateDocumentoAsync(1, new DocumentoVehiculoSaveRequest
        {
            IdUsuarioRegistro = 99,
            TipoDocumento = "tarjeta_circulacion",
            ArchivoUrl = "/documentos/tarjeta.pdf"
        });
        Assert.Equal(ServiceStatus.Invalid, sinUsuario.Status);

        var documento = await service.CreateDocumentoAsync(1, new DocumentoVehiculoSaveRequest
        {
            IdUsuarioRegistro = 1,
            TipoDocumento = "tarjeta_circulacion",
            NumeroDocumento = "ABC123",
            ArchivoUrl = "/documentos/tarjeta.pdf"
        });

        Assert.Equal(ServiceStatus.Ok, documento.Status);
        Assert.Equal(1, await db.DocumentosVehiculos.CountAsync());
    }

    [Fact]
    public async Task Modelos_FiltranPorMarca()
    {
        using var db = NewDb();
        SeedCatalogos(db);
        db.MarcasVehiculos.Add(new MarcasVehiculo
        {
            IdMarca = 2, NombreMarca = "Honda", Activo = true
        });
        db.ModelosVehiculos.Add(new ModelosVehiculo
        {
            IdModelo = 2,
            IdMarca = 2,
            IdTipoVehiculo = 1,
            NombreModelo = "Civic",
            AnioInicio = 2020,
            TipoCombustible = "gasolina",
            Transmision = "automatica"
        });
        await db.SaveChangesAsync();

        var modelos = await new VehiculoService(db).GetModelosAsync(1);

        Assert.Single(modelos);
        Assert.Equal("Corolla", modelos[0].NombreModelo);
    }
}
