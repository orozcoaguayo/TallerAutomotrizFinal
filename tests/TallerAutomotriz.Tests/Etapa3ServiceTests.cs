using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;
using TallerAutomotriz.Infrastructure.Services;

namespace TallerAutomotriz.Tests;

/// <summary>
/// Pruebas aisladas de citas, recepciones y órdenes con el proveedor en memoria de EF Core.
/// Ninguna prueba conecta con TallerAutomotrizDB ni ejecuta EnsureCreated/EnsureDeleted.
/// </summary>
public sealed class Etapa3ServiceTests
{
    private static TallerAutomotrizDbContext NewDb() => new(
        new DbContextOptionsBuilder<TallerAutomotrizDbContext>()
            .UseInMemoryDatabase($"taller-etapa3-{Guid.NewGuid():N}")
            .Options);

    private static void SeedBase(TallerAutomotrizDbContext db)
    {
        db.Clientes.Add(new Cliente
        {
            IdCliente = 1,
            TipoPersona = "fisica",
            NombreRazonSocial = "Juan Pérez",
            Rfc = "RFC010101AAA",
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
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
        db.Empleados.AddRange(
            Empleado(1, "Ana", "Recepción"),
            Empleado(2, "Luis", "Taller"),
            Empleado(3, "Marta", "Taller"));
        db.Usuarios.Add(new Usuario
        {
            IdUsuario = 1,
            NombreUsuario = "usuario_prueba",
            CorreoElectronico = "prueba@taller.mx",
            ContrasenaHash = "hash",
            AlgoritmoHash = "PBKDF2",
            FechaCreacion = DateTime.UtcNow,
            Activo = true
        });
        db.CatalogoServicios.Add(new CatalogoServicio
        {
            IdServicio = 1,
            CodigoServicio = "SRV-001",
            NombreServicio = "Cambio de aceite",
            IdImpuesto = 1,
            PrecioBase = 500,
            HorasEstandar = 1,
            GarantiaDias = 30,
            Activo = true
        });
        db.EstadosOrdens.AddRange(
            new EstadosOrden
            {
                IdEstadoOrden = 1, ClaveEstado = "recibida", NombreEstado = "Recibida",
                OrdenFlujo = 1, EsFinal = false
            },
            new EstadosOrden
            {
                IdEstadoOrden = 2, ClaveEstado = "en_proceso", NombreEstado = "En proceso",
                OrdenFlujo = 2, EsFinal = false
            },
            new EstadosOrden
            {
                IdEstadoOrden = 3, ClaveEstado = "entregada", NombreEstado = "Entregada",
                OrdenFlujo = 3, EsFinal = true
            });
        db.SaveChanges();
    }

    private static Empleado Empleado(int id, string nombre, string area) => new()
    {
        IdEmpleado = id,
        IdPuesto = 1,
        NumeroEmpleado = $"EMP{id:000}",
        Nombre = nombre,
        ApellidoPaterno = "Prueba",
        Curp = "CURP010101AAA",
        Rfc = "RFC010101AAA",
        Nss = "NSS010101",
        FechaNacimiento = new DateOnly(1990, 1, 1),
        FechaIngreso = new DateOnly(2020, 1, 1),
        SalarioDiario = 500,
        Estatus = "activo"
    };

    private static CitaSaveRequest CitaRequest(
        int idAsesor, DateTime inicio, short duracion = 60) => new()
    {
        IdCliente = 1,
        IdVehiculo = 1,
        IdEmpleadoAsesor = idAsesor,
        FechaHoraProgramada = inicio,
        DuracionEstimadaMin = duracion,
        Canal = "web",
        MotivoVisita = "Revisión general",
        IdServicios = new[] { 1 }
    };

    private static RecepcionSaveRequest RecepcionRequest(int? idCita = null) => new()
    {
        IdCita = idCita,
        IdCliente = 1,
        IdVehiculo = 1,
        IdEmpleadoRecepciona = 1,
        NivelCombustible = "1/2",
        MotivoIngreso = "Revisión general",
        Kilometraje = 45000
    };

    private static OrdenCreacionRequest OrdenRequest(int idRecepcion) => new()
    {
        IdRecepcion = idRecepcion,
        IdEmpleadoAsesor = 2,
        IdUsuario = 1,
        TipoOrden = "correctivo",
        Prioridad = "normal",
        Comentario = "Apertura de prueba"
    };

    // ------------------------- Validadores -------------------------

    [Fact]
    public void Validadores_CitasYOrdenes_RechazanValoresFueraDeCheck()
    {
        var cita = CitaValidator.ValidateSave(new CitaSaveRequest
        {
            IdCliente = 1, IdVehiculo = 1,
            FechaHoraProgramada = DateTime.UtcNow.AddHours(1),
            DuracionEstimadaMin = 0, Canal = "humo", MotivoVisita = ""
        });
        Assert.False(cita.IsValid);
        Assert.Contains(cita.Errors, e => e.Contains("DuracionEstimadaMin"));
        Assert.Contains(cita.Errors, e => e.Contains("Canal"));

        var cancelacion = CitaValidator.ValidateCambioEstatus(
            new CitaCambioEstatusRequest { Estatus = "cancelada" });
        Assert.False(cancelacion.IsValid);
        Assert.Contains(cancelacion.Errors, e => e.Contains("MotivoCancelacion"));

        var asignacion = OrdenValidator.ValidateAsignacion(
            new AsignacionOrdenSaveRequest { IdEmpleado = 2, RolAsignacion = "chofer" });
        Assert.False(asignacion.IsValid);
        Assert.Contains(asignacion.Errors, e => e.Contains("RolAsignacion"));
    }

    // ------------------------- Citas -------------------------

    [Fact]
    public async Task CitaCreate_ConflictoSeCalculaSoloPorAsesor()
    {
        using var db = NewDb();
        SeedBase(db);
        var service = new CitaService(db);
        var inicio = DateTime.UtcNow.AddDays(1).AddHours(10);

        var primera = await service.CreateAsync(CitaRequest(1, inicio, 60));
        Assert.Equal(ServiceStatus.Ok, primera.Status);

        var otroAsesor = await service.CreateAsync(CitaRequest(2, inicio, 60));
        Assert.Equal(ServiceStatus.Ok, otroAsesor.Status);

        var solape = await service.CreateAsync(CitaRequest(1, inicio.AddMinutes(30), 60));
        Assert.Equal(ServiceStatus.Conflict, solape.Status);

        var contigua = await service.CreateAsync(CitaRequest(1, inicio.AddMinutes(60), 30));
        Assert.Equal(ServiceStatus.Ok, contigua.Status);

        Assert.Equal(3, await db.Citas.CountAsync());
    }

    [Fact]
    public async Task CitaChangeStatus_CanceladaLiberaElHorarioDelAsesor()
    {
        using var db = NewDb();
        SeedBase(db);
        var service = new CitaService(db);
        var inicio = DateTime.UtcNow.AddDays(2).AddHours(9);

        var cita = await service.CreateAsync(CitaRequest(1, inicio, 60));
        Assert.Equal(ServiceStatus.Ok, cita.Status);

        var cambio = await service.ChangeStatusAsync(cita.Data!.IdCita,
            new CitaCambioEstatusRequest
            {
                Estatus = "cancelada", MotivoCancelacion = "El cliente canceló"
            });
        Assert.Equal(ServiceStatus.Ok, cambio.Status);
        Assert.Equal("cancelada", cambio.Data!.Estatus);
        Assert.Equal("El cliente canceló", cambio.Data.MotivoCancelacion);

        var disponibilidad = await service.GetDisponibilidadAsync(1, inicio, 60);
        Assert.True(disponibilidad.Disponible);
        Assert.Empty(disponibilidad.Conflictos);
    }

    [Fact]
    public async Task CitaUpdate_ExcluyeLaMismaCitaDelCalculoDeSolape()
    {
        using var db = NewDb();
        SeedBase(db);
        var service = new CitaService(db);
        var inicio = DateTime.UtcNow.AddDays(3).AddHours(11);

        var cita = await service.CreateAsync(CitaRequest(1, inicio, 60));
        var reprogramada = await service.UpdateAsync(cita.Data!.IdCita,
            CitaRequest(1, inicio.AddMinutes(15), 60));

        Assert.Equal(ServiceStatus.Ok, reprogramada.Status);
        Assert.Equal(inicio.AddMinutes(15), reprogramada.Data!.FechaHoraProgramada);
        Assert.Single(await db.Citas.ToListAsync());
    }

    // ------------------------- Recepciones -------------------------

    [Fact]
    public async Task RecepcionDesdeCita_MarcaCitaAtendidaYRegistraKilometraje()
    {
        using var db = NewDb();
        SeedBase(db);
        var citas = new CitaService(db);
        var recepciones = new RecepcionService(db);

        var cita = await citas.CreateAsync(CitaRequest(1, DateTime.UtcNow.AddDays(1).AddHours(8)));
        Assert.Equal(ServiceStatus.Ok, cita.Status);

        var recepcion = await recepciones.CreateAsync(RecepcionRequest(cita.Data!.IdCita));
        Assert.Equal(ServiceStatus.Ok, recepcion.Status);
        Assert.StartsWith("RC-", recepcion.Data!.FolioRecepcion);
        Assert.Equal(45000, recepcion.Data.KilometrajeRegistrado);

        var citaGuardada = await db.Citas.FindAsync(cita.Data.IdCita);
        Assert.Equal("atendida", citaGuardada!.Estatus);

        var lectura = await db.HistorialKilometrajes.SingleAsync();
        Assert.Equal(45000, lectura.Kilometraje);
        Assert.Equal("recepcion", lectura.Fuente);
        Assert.Equal(recepcion.Data.IdRecepcion, lectura.IdRecepcion);
    }

    [Fact]
    public async Task RecepcionCreate_RechazaCitaYaConvertida()
    {
        using var db = NewDb();
        SeedBase(db);
        var citas = new CitaService(db);
        var recepciones = new RecepcionService(db);

        var cita = await citas.CreateAsync(CitaRequest(1, DateTime.UtcNow.AddDays(1).AddHours(8)));
        Assert.Equal(ServiceStatus.Ok, (await recepciones.CreateAsync(RecepcionRequest(cita.Data!.IdCita))).Status);

        var segunda = await recepciones.CreateAsync(RecepcionRequest(cita.Data.IdCita));
        Assert.Equal(ServiceStatus.Conflict, segunda.Status);
        Assert.Equal(1, await db.Recepciones.CountAsync());
    }

    // ------------------------- Órdenes -------------------------

    [Fact]
    public async Task OrdenCreate_GeneraFolioYPrimerHistorialEnUnaSolaOperacion()
    {
        using var db = NewDb();
        SeedBase(db);
        var recepciones = new RecepcionService(db);
        var ordenes = new OrdenService(db);

        var recepcion = await recepciones.CreateAsync(RecepcionRequest());
        Assert.Equal(ServiceStatus.Ok, recepcion.Status);

        var orden = await ordenes.CreateFromRecepcionAsync(OrdenRequest(recepcion.Data!.IdRecepcion));
        Assert.Equal(ServiceStatus.Ok, orden.Status);
        Assert.StartsWith("OT-", orden.Data!.FolioOrden);
        Assert.Equal("recibida", orden.Data.ClaveEstado);

        var historial = await db.HistorialEstadoOrdens.SingleAsync();
        Assert.Equal(orden.Data.IdOrdenTrabajo, historial.IdOrdenTrabajo);
        Assert.Null(historial.IdEstadoAnterior);
        Assert.Equal(1, historial.IdEstadoNuevo);
        Assert.Equal(1, historial.IdUsuario);

        var duplicada = await ordenes.CreateFromRecepcionAsync(OrdenRequest(recepcion.Data.IdRecepcion));
        Assert.Equal(ServiceStatus.Conflict, duplicada.Status);
    }

    [Fact]
    public async Task OrdenChangeStatus_RegistraHistorialYCierraEstadoFinal()
    {
        using var db = NewDb();
        SeedBase(db);
        var recepciones = new RecepcionService(db);
        var ordenes = new OrdenService(db);

        var recepcion = await recepciones.CreateAsync(RecepcionRequest());
        var orden = await ordenes.CreateFromRecepcionAsync(OrdenRequest(recepcion.Data!.IdRecepcion));

        var cambio = await ordenes.ChangeStatusAsync(orden.Data!.IdOrdenTrabajo,
            new OrdenCambioEstadoRequest
            {
                IdEstadoOrden = 2, IdUsuario = 1, Comentario = "Inicia diagnóstico"
            });
        Assert.Equal(ServiceStatus.Ok, cambio.Status);

        var cierre = await ordenes.ChangeStatusAsync(orden.Data.IdOrdenTrabajo,
            new OrdenCambioEstadoRequest { IdEstadoOrden = 3, IdUsuario = 1 });
        Assert.Equal(ServiceStatus.Ok, cierre.Status);
        Assert.Equal("entregada", cierre.Data!.ClaveEstado);
        Assert.NotNull(cierre.Data.FechaCierre);

        Assert.Equal(3, await db.HistorialEstadoOrdens.CountAsync());
        var posterior = await ordenes.ChangeStatusAsync(orden.Data.IdOrdenTrabajo,
            new OrdenCambioEstadoRequest { IdEstadoOrden = 2, IdUsuario = 1 });
        Assert.Equal(ServiceStatus.Conflict, posterior.Status);
    }

    [Fact]
    public async Task OrdenAssign_ValidaDisponibilidadDeTecnicosYLibera()
    {
        using var db = NewDb();
        SeedBase(db);
        var recepciones = new RecepcionService(db);
        var ordenes = new OrdenService(db);

        var recepcionA = await recepciones.CreateAsync(RecepcionRequest());
        var recepcionB = await recepciones.CreateAsync(new RecepcionSaveRequest
        {
            IdCliente = 1, IdVehiculo = 1, IdEmpleadoRecepciona = 1,
            NivelCombustible = "lleno", MotivoIngreso = "Segunda recepción"
        });
        var ordenA = await ordenes.CreateFromRecepcionAsync(OrdenRequest(recepcionA.Data!.IdRecepcion));
        var ordenB = await ordenes.CreateFromRecepcionAsync(OrdenRequest(recepcionB.Data!.IdRecepcion));

        var asignacion = await ordenes.AssignAsync(ordenA.Data!.IdOrdenTrabajo,
            new AsignacionOrdenSaveRequest { IdEmpleado = 2, RolAsignacion = "tecnico_lider" });
        Assert.Equal(ServiceStatus.Ok, asignacion.Status);

        var ocupado = await ordenes.AssignAsync(ordenB.Data!.IdOrdenTrabajo,
            new AsignacionOrdenSaveRequest { IdEmpleado = 2, RolAsignacion = "tecnico_apoyo" });
        Assert.Equal(ServiceStatus.Conflict, ocupado.Status);

        // El asesor no se considera técnico: puede estar en varias órdenes.
        var asesor = await ordenes.AssignAsync(ordenB.Data.IdOrdenTrabajo,
            new AsignacionOrdenSaveRequest { IdEmpleado = 1, RolAsignacion = "asesor" });
        Assert.Equal(ServiceStatus.Ok, asesor.Status);

        var liberacion = await ordenes.ReleaseAsync(ordenA.Data.IdOrdenTrabajo,
            asignacion.Data!.IdAsignacionOrden);
        Assert.Equal(ServiceStatus.Ok, liberacion.Status);
        Assert.NotNull(liberacion.Data!.FechaLiberacion);

        var reasignacion = await ordenes.AssignAsync(ordenB.Data.IdOrdenTrabajo,
            new AsignacionOrdenSaveRequest { IdEmpleado = 2, RolAsignacion = "tecnico_apoyo" });
        Assert.Equal(ServiceStatus.Ok, reasignacion.Status);
    }
}
