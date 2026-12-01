using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;
using TallerAutomotriz.Infrastructure.Services;

namespace TallerAutomotriz.Tests;

/// <summary>Pruebas aisladas del módulo de empleados y RR. HH. con EF InMemory.</summary>
public sealed class ModuloEmpleadosTests
{
    private static TallerAutomotrizDbContext NewDb() => new(
        new DbContextOptionsBuilder<TallerAutomotrizDbContext>()
            .UseInMemoryDatabase($"taller-empleados-{Guid.NewGuid():N}")
            .Options);

    private static void Seed(TallerAutomotrizDbContext db)
    {
        db.Puestos.Add(new Puesto
        {
            IdPuesto = 1, NombrePuesto = "Mecánico", Area = "Taller",
            SalarioDiarioMinimo = 300, SalarioDiarioMaximo = 700, RequiereCertificacion = false
        });
        db.Especialidades.Add(new Especialidade
        {
            IdEspecialidad = 1, NombreEspecialidad = "Motor", SistemaVehicular = "Motor"
        });
        db.Turnos.Add(new Turno
        {
            IdTurno = 1, NombreTurno = "Matutino",
            HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0),
            MinutosDescanso = 60, Activo = true
        });
        db.SaveChanges();
    }

    private static EmpleadoSaveRequest Request(
        string numero = "EMP001", string curp = "CURP010101HDFRRN01",
        string rfc = "XAXX010101AB1", string nss = "12345678901") => new()
    {
        IdPuesto = 1,
        NumeroEmpleado = numero,
        Nombre = "Luis",
        ApellidoPaterno = "Ramírez",
        Curp = curp,
        Rfc = rfc,
        Nss = nss,
        FechaNacimiento = new DateOnly(1990, 1, 1),
        FechaIngreso = new DateOnly(2020, 1, 1),
        SalarioDiario = 500,
        Estatus = "activo"
    };

    [Fact]
    public void Validator_RechazaCurpRfcNssYSalarioInvalidos()
    {
        var request = Request(curp: "X", rfc: "Y", nss: "Z");
        request.SalarioDiario = 0;

        var result = EmpleadoValidator.ValidateEmpleado(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("CURP"));
        Assert.Contains(result.Errors, e => e.Contains("RFC"));
        Assert.Contains(result.Errors, e => e.Contains("NSS"));
        Assert.Contains(result.Errors, e => e.Contains("SalarioDiario"));
    }

    [Fact]
    public async Task Create_NormalizaMayusculasYRechazaDuplicados()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);

        var creado = await service.CreateAsync(Request(curp: "curp010101hdfrrn01", rfc: "XAXX010101AB1"));
        Assert.Equal(ServiceStatus.Ok, creado.Status);
        Assert.Equal("CURP010101HDFRRN01", creado.Data!.Curp);
        Assert.Equal("XAXX010101AB1", creado.Data.Rfc);

        var duplicado = await service.CreateAsync(Request(numero: "EMP002"));
        Assert.Equal(ServiceStatus.Conflict, duplicado.Status);
        Assert.Equal(1, await db.Empleados.CountAsync());
    }

    [Fact]
    public async Task Especialidad_SeCreaYActualizaSinDuplicar()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);
        var empleado = await service.CreateAsync(Request());

        var alta = await service.AddEspecialidadAsync(empleado.Data!.IdEmpleado,
            new EmpleadoEspecialidadSaveRequest
            {
                IdEspecialidad = 1, NivelDominio = "basico", AniosExperiencia = 2
            });
        Assert.Equal(ServiceStatus.Ok, alta.Status);

        var actualizacion = await service.AddEspecialidadAsync(empleado.Data.IdEmpleado,
            new EmpleadoEspecialidadSaveRequest
            {
                IdEspecialidad = 1, NivelDominio = "experto", AniosExperiencia = 8
            });
        Assert.Equal(ServiceStatus.Ok, actualizacion.Status);
        Assert.Equal("experto", actualizacion.Data!.NivelDominio);
        Assert.Equal(1, await db.EmpleadoEspecialidads.CountAsync());
    }

    [Fact]
    public async Task Horario_RechazaDuplicadoPorDiaYVigencia()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);
        var empleado = await service.CreateAsync(Request());
        var horario = new HorarioEmpleadoSaveRequest
        {
            IdTurno = 1, DiaSemana = 1, FechaInicioVigencia = new DateOnly(2026, 1, 1)
        };

        Assert.Equal(ServiceStatus.Ok,
            (await service.AddHorarioAsync(empleado.Data!.IdEmpleado, horario)).Status);
        Assert.Equal(ServiceStatus.Conflict,
            (await service.AddHorarioAsync(empleado.Data.IdEmpleado, horario)).Status);
    }

    [Fact]
    public async Task Asistencia_ActualizaElMismoDiaSinDuplicar()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);
        var empleado = await service.CreateAsync(Request());
        var fecha = new DateOnly(2026, 2, 10);

        var alta = await service.SaveAsistenciaAsync(empleado.Data!.IdEmpleado,
            new AsistenciaSaveRequest
            {
                Fecha = fecha, HoraEntrada = new TimeOnly(8, 5), MinutosRetardo = 5,
                Estatus = "retardo"
            });
        Assert.Equal(ServiceStatus.Ok, alta.Status);

        var cambio = await service.SaveAsistenciaAsync(empleado.Data.IdEmpleado,
            new AsistenciaSaveRequest
            {
                Fecha = fecha, HoraEntrada = new TimeOnly(8, 0),
                HoraSalida = new TimeOnly(16, 0), Estatus = "presente"
            });
        Assert.Equal(ServiceStatus.Ok, cambio.Status);
        Assert.Equal("presente", cambio.Data!.Estatus);
        Assert.Equal(1, await db.Asistencias.CountAsync());
    }

    [Fact]
    public async Task Vacacion_RequiereAutorizadorParaAprobarYCierraSolicitud()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);
        var empleado = await service.CreateAsync(Request());
        var jefe = await service.CreateAsync(Request(
            numero: "EMP002", curp: "CURP020202HDFRRN02", rfc: "XEXX010101AB2", nss: "22345678901"));

        var solicitud = await service.AddVacacionAsync(empleado.Data!.IdEmpleado,
            new VacacionSaveRequest
            {
                TipoAusencia = "vacaciones",
                FechaInicio = new DateOnly(2026, 3, 2),
                FechaFin = new DateOnly(2026, 3, 6),
                DiasHabiles = 5,
                Motivo = "Viaje familiar"
            });
        Assert.Equal(ServiceStatus.Ok, solicitud.Status);
        Assert.Equal("solicitada", solicitud.Data!.Estatus);

        var sinAutorizador = await service.ChangeVacacionStatusAsync(
            empleado.Data.IdEmpleado, solicitud.Data.IdVacacion,
            new VacacionEstatusRequest { Estatus = "aprobada" });
        Assert.Equal(ServiceStatus.Invalid, sinAutorizador.Status);

        var aprobada = await service.ChangeVacacionStatusAsync(
            empleado.Data.IdEmpleado, solicitud.Data.IdVacacion,
            new VacacionEstatusRequest
            {
                Estatus = "aprobada", IdEmpleadoAutoriza = jefe.Data!.IdEmpleado
            });
        Assert.Equal(ServiceStatus.Ok, aprobada.Status);
        Assert.Equal("aprobada", aprobada.Data!.Estatus);

        var reabrir = await service.ChangeVacacionStatusAsync(
            empleado.Data.IdEmpleado, solicitud.Data.IdVacacion,
            new VacacionEstatusRequest { Estatus = "rechazada" });
        Assert.Equal(ServiceStatus.Conflict, reabrir.Status);
    }

    [Fact]
    public async Task Puesto_RechazaAreaFueraDelCheckYNombreDuplicado()
    {
        using var db = NewDb();
        Seed(db);
        var service = new EmpleadoService(db);

        var areaInvalida = await service.CreatePuestoAsync(new PuestoSaveRequest
        {
            NombrePuesto = "Pintor", Area = "Pintura",
            SalarioDiarioMinimo = 100, SalarioDiarioMaximo = 200
        });
        Assert.Equal(ServiceStatus.Invalid, areaInvalida.Status);

        var duplicado = await service.CreatePuestoAsync(new PuestoSaveRequest
        {
            NombrePuesto = "Mecánico", Area = "Taller",
            SalarioDiarioMinimo = 100, SalarioDiarioMaximo = 200
        });
        Assert.Equal(ServiceStatus.Conflict, duplicado.Status);
    }
}
