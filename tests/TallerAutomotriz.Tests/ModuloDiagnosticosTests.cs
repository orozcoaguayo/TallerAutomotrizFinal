using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;
using TallerAutomotriz.Infrastructure.Services;

namespace TallerAutomotriz.Tests;

/// <summary>Pruebas aisladas de diagnósticos y cotizaciones con EF InMemory.</summary>
public sealed class ModuloDiagnosticosTests
{
    private static TallerAutomotrizDbContext NewDb() => new(
        new DbContextOptionsBuilder<TallerAutomotrizDbContext>()
            .UseInMemoryDatabase($"taller-diagnosticos-{Guid.NewGuid():N}")
            .Options);

    private static void Seed(TallerAutomotrizDbContext db)
    {
        db.Empleados.Add(new Empleado
        {
            IdEmpleado = 1,
            IdPuesto = 1,
            NumeroEmpleado = "EMP001",
            Nombre = "Ana",
            ApellidoPaterno = "López",
            Curp = "CURP010101MDFRNN01",
            Rfc = "XAXX010101AB1",
            Nss = "12345678901",
            FechaNacimiento = new DateOnly(1990, 1, 1),
            FechaIngreso = new DateOnly(2020, 1, 1),
            SalarioDiario = 500,
            Estatus = "activo"
        });
        db.OrdenesTrabajos.Add(new OrdenesTrabajo
        {
            IdOrdenTrabajo = 1,
            IdRecepcion = 1,
            IdEstadoOrden = 1,
            IdEmpleadoAsesor = 1,
            FolioOrden = "OT-0001",
            TipoOrden = "general",
            Prioridad = "normal",
            FechaApertura = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc)
        });
        db.CatalogoFallas.Add(new CatalogoFalla
        {
            IdFalla = 1,
            CodigoFalla = "P0300",
            NombreFalla = "Falla de encendido",
            SistemaAfectado = "motor",
            Severidad = "grave",
            EsCodigoDtc = true
        });
        db.DiagnosticoPruebas.Add(new DiagnosticoPrueba
        {
            IdPruebaDiagnostico = 1,
            CodigoPrueba = "PR-01",
            NombrePrueba = "Prueba de compresión",
            SistemaVehicular = "motor",
            DuracionEstimadaMin = 30,
            Activo = true
        });
        db.UnidadesMedida.Add(new UnidadesMedidum
        {
            IdUnidadMedida = 1,
            ClaveUnidad = "BAR",
            NombreUnidad = "Bar",
            TipoMagnitud = "presion"
        });
        db.Impuestos.Add(new Impuesto
        {
            IdImpuesto = 1,
            NombreImpuesto = "IVA 16%",
            ClaveSat = "002",
            TipoFactor = "tasa",
            Tasa = 0.16m,
            AplicaA = "traslado",
            VigenteDesde = new DateOnly(2020, 1, 1),
            Activo = true
        });
        db.CatalogoServicios.Add(new CatalogoServicio
        {
            IdServicio = 1,
            IdImpuesto = 1,
            CodigoServicio = "SV-01",
            NombreServicio = "Afinación",
            PrecioBase = 1000,
            HorasEstandar = 2,
            GarantiaDias = 30,
            Activo = true
        });
        db.SaveChanges();
    }

    private static DiagnosticoSaveRequest NuevoDiagnostico() => new()
    {
        IdOrdenTrabajo = 1,
        IdEmpleadoTecnico = 1,
        SintomaConfirmado = "El motor falla en ralentí",
        RequiereReparacion = true
    };

    private static async Task<DiagnosticoService> CrearDiagnosticoAsync(TallerAutomotrizDbContext db)
    {
        var service = new DiagnosticoService(db);
        var creado = await service.CreateAsync(NuevoDiagnostico());
        Assert.Equal(ServiceStatus.Ok, creado.Status);
        return service;
    }

    [Fact]
    public void Validator_RechazaSistemaSeveridadYPrioridadInvalidos()
    {
        var falla = DiagnosticoValidator.ValidateCatalogoFalla(new CatalogoFallaSaveRequest
        {
            CodigoFalla = "P0300",
            NombreFalla = "Falla",
            SistemaAfectado = "pintura",
            Severidad = "altisima"
        });
        Assert.False(falla.IsValid);
        Assert.Contains(falla.Errors, e => e.Contains("SistemaAfectado"));
        Assert.Contains(falla.Errors, e => e.Contains("Severidad"));

        var diagnostico = DiagnosticoValidator.ValidateFalla(new DiagnosticoFallaSaveRequest
        {
            IdFalla = 1,
            PrioridadReparacion = 9
        });
        Assert.False(diagnostico.IsValid);
        Assert.Contains(diagnostico.Errors, e => e.Contains("PrioridadReparacion"));
    }

    [Fact]
    public async Task Create_IniciaEnProcesoYExigeTecnicoActivo()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearDiagnosticoAsync(db);

        var detalle = await service.GetAsync(1);
        Assert.NotNull(detalle);
        Assert.Equal("en_proceso", detalle!.Diagnostico.Estatus);
        Assert.Equal("Ana López", detalle.Diagnostico.NombreTecnico);
        Assert.Equal("OT-0001", detalle.Diagnostico.FolioOrden);

        db.Empleados.Single(e => e.IdEmpleado == 1).Estatus = "baja";
        await db.SaveChangesAsync();

        var inactivo = await service.CreateAsync(NuevoDiagnostico());
        Assert.Equal(ServiceStatus.Invalid, inactivo.Status);
    }

    [Fact]
    public async Task Falla_RechazaDuplicadoYPrioridadFueraDeRango()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearDiagnosticoAsync(db);

        var alta = await service.AddFallaAsync(1, new DiagnosticoFallaSaveRequest
        {
            IdFalla = 1,
            CausaProbable = "Bujía desgastada",
            Confirmada = true,
            PrioridadReparacion = 2
        });
        Assert.Equal(ServiceStatus.Ok, alta.Status);
        Assert.Equal("P0300", alta.Data!.CodigoFalla);

        var duplicado = await service.AddFallaAsync(1, new DiagnosticoFallaSaveRequest
        {
            IdFalla = 1,
            PrioridadReparacion = 3
        });
        Assert.Equal(ServiceStatus.Conflict, duplicado.Status);

        var invalida = await service.AddFallaAsync(1, new DiagnosticoFallaSaveRequest
        {
            IdFalla = 1,
            PrioridadReparacion = 0
        });
        Assert.Equal(ServiceStatus.Invalid, invalida.Status);
    }

    [Fact]
    public async Task Resultado_CalculaDentroDeRangoYNoSeBorraSiEstaEnUso()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearDiagnosticoAsync(db);

        var resultado = await service.AddResultadoAsync(1, new ResultadoPruebaSaveRequest
        {
            IdPruebaDiagnostico = 1,
            IdUnidadMedida = 1,
            ParametroMedido = "Compresión cilindro 1",
            ValorMedido = 12.5m,
            RangoMinimo = 10m,
            RangoMaximo = 14m
        });
        Assert.Equal(ServiceStatus.Ok, resultado.Status);
        Assert.True(resultado.Data!.DentroDeRango);

        var falla = await service.AddFallaAsync(1, new DiagnosticoFallaSaveRequest
        {
            IdFalla = 1,
            IdResultadoPrueba = resultado.Data.IdResultadoPrueba,
            PrioridadReparacion = 2
        });
        Assert.Equal(ServiceStatus.Ok, falla.Status);

        var eliminar = await service.RemoveResultadoAsync(1, resultado.Data.IdResultadoPrueba);
        Assert.Equal(ServiceStatus.Conflict, eliminar.Status);
    }

    [Fact]
    public async Task Observacion_ValidaTipoYEmpleado()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearDiagnosticoAsync(db);

        var invalida = await service.AddObservacionAsync(1, new ObservacionDiagnosticoSaveRequest
        {
            IdEmpleado = 1,
            TipoObservacion = "otro",
            Texto = "Texto"
        });
        Assert.Equal(ServiceStatus.Invalid, invalida.Status);

        var valida = await service.AddObservacionAsync(1, new ObservacionDiagnosticoSaveRequest
        {
            IdEmpleado = 1,
            TipoObservacion = "hallazgo",
            Texto = "Fuga en la tapa de válvulas",
            VisibleCliente = true
        });
        Assert.Equal(ServiceStatus.Ok, valida.Status);
        Assert.Equal("Ana López", valida.Data!.NombreEmpleado);
    }

    private static async Task<CotizacionService> CrearCotizacionAsync(TallerAutomotrizDbContext db)
    {
        var service = new CotizacionService(db);
        var creada = await service.CreateAsync(new CotizacionSaveRequest
        {
            IdOrdenTrabajo = 1,
            IdEmpleadoElabora = 1,
            Notas = "Cotización inicial"
        });
        Assert.Equal(ServiceStatus.Ok, creada.Status);
        return service;
    }

    private static VersionCotizacionSaveRequest VersionConIva() => new()
    {
        FechaVigencia = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)),
        Detalles = new[]
        {
            new DetalleCotizacionSaveRequest
            {
                IdServicio = 1,
                IdImpuesto = 1,
                DescripcionConcepto = "Afinación mayor",
                Cantidad = 2,
                PrecioUnitario = 1000,
                DescuentoPct = 10
            }
        }
    };

    [Fact]
    public async Task Cotizacion_GeneraFolioYCalculaTotalesConImpuesto()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearCotizacionAsync(db);

        var resumen = await service.GetAsync(1);
        Assert.NotNull(resumen);
        Assert.StartsWith("CT-", resumen!.Cotizacion.FolioCotizacion);
        Assert.Equal("borrador", resumen.Cotizacion.Estatus);

        var version = await service.AddVersionAsync(1, VersionConIva());
        Assert.Equal(ServiceStatus.Ok, version.Status);
        Assert.Equal(1, version.Data!.NumeroVersion);
        Assert.Equal(2000m, version.Data.Subtotal);
        Assert.Equal(200m, version.Data.Descuento);
        Assert.Equal(288m, version.Data.ImpuestosTotal);
        Assert.Equal(2088m, version.Data.Total);

        var detalle = await service.GetAsync(1);
        Assert.Single(detalle!.Versiones);
        var linea = Assert.Single(detalle.Versiones[0].Detalles);
        Assert.Equal("Afinación", linea.NombreServicio);
        Assert.Equal(1800m, linea.Importe - linea.ImporteDescuento);
    }

    [Fact]
    public async Task Cotizacion_ExigeVersionAntesDeEnviarYNoReabreCerradas()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearCotizacionAsync(db);

        var sinVersion = await service.ChangeStatusAsync(1,
            new CotizacionEstatusRequest { Estatus = "enviada" });
        Assert.Equal(ServiceStatus.Conflict, sinVersion.Status);

        Assert.Equal(ServiceStatus.Ok, (await service.AddVersionAsync(1, VersionConIva())).Status);

        var enviada = await service.ChangeStatusAsync(1,
            new CotizacionEstatusRequest { Estatus = "enviada" });
        Assert.Equal(ServiceStatus.Ok, enviada.Status);

        var aceptada = await service.ChangeStatusAsync(1,
            new CotizacionEstatusRequest { Estatus = "aceptada" });
        Assert.Equal(ServiceStatus.Ok, aceptada.Status);

        var reabrir = await service.ChangeStatusAsync(1,
            new CotizacionEstatusRequest { Estatus = "borrador" });
        Assert.Equal(ServiceStatus.Conflict, reabrir.Status);

        var versionCerrada = await service.AddVersionAsync(1, VersionConIva());
        Assert.Equal(ServiceStatus.Conflict, versionCerrada.Status);
    }

    [Fact]
    public async Task Autorizacion_RequiereCotizacionEnviadaYAceptaDecision()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearCotizacionAsync(db);
        var version = await service.AddVersionAsync(1, VersionConIva());
        Assert.Equal(ServiceStatus.Ok, version.Status);

        var antesDeEnviar = await service.AddAutorizacionAsync(1, version.Data!.IdVersionCotizacion,
            new AutorizacionCotizacionSaveRequest
            {
                Decision = "aprobada",
                NombreQuienAutoriza = "Cliente Prueba",
                Medio = "presencial"
            });
        Assert.Equal(ServiceStatus.Conflict, antesDeEnviar.Status);

        await service.ChangeStatusAsync(1, new CotizacionEstatusRequest { Estatus = "enviada" });

        var autorizacion = await service.AddAutorizacionAsync(1, version.Data.IdVersionCotizacion,
            new AutorizacionCotizacionSaveRequest
            {
                Decision = "aprobada",
                AlcanceAprobado = "Afinación completa",
                NombreQuienAutoriza = "Cliente Prueba",
                Medio = "presencial"
            });
        Assert.Equal(ServiceStatus.Ok, autorizacion.Status);
        Assert.Equal("otorgada", autorizacion.Data!.EstatusAutorizacion);

        var detalle = await service.GetAsync(1);
        Assert.Equal("aceptada", detalle!.Cotizacion.Estatus);
        Assert.Single(detalle.Versiones[0].Autorizaciones);

        var segunda = await service.AddAutorizacionAsync(1, version.Data.IdVersionCotizacion,
            new AutorizacionCotizacionSaveRequest
            {
                Decision = "rechazada",
                NombreQuienAutoriza = "Cliente Prueba",
                Medio = "correo"
            });
        Assert.Equal(ServiceStatus.Conflict, segunda.Status);
    }

    [Fact]
    public async Task Version_RechazaConceptoSinServicioRefaccionNiDescripcion()
    {
        using var db = NewDb();
        Seed(db);
        var service = await CrearCotizacionAsync(db);

        var version = await service.AddVersionAsync(1, new VersionCotizacionSaveRequest
        {
            FechaVigencia = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            Detalles = new[]
            {
                new DetalleCotizacionSaveRequest
                {
                    IdImpuesto = 1,
                    Cantidad = 1,
                    PrecioUnitario = 100
                }
            }
        });

        Assert.Equal(ServiceStatus.Invalid, version.Status);
        Assert.Contains(version.Errors, e => e.Contains("requiere servicio"));
    }
}
