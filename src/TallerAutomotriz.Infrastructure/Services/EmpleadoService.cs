using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Empleados y recursos humanos sobre las tablas existentes. No se crean columnas nuevas:
/// el historial se compone de especialidades, certificaciones, horarios, asistencias y vacaciones.
/// </summary>
public sealed class EmpleadoService : IEmpleadoService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public EmpleadoService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<EmpleadoDto>> ListAsync(
        string? texto, string? estatus, int? idPuesto, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Empleados
            .AsNoTracking()
            .Include(e => e.IdPuestoNavigation)
            .Include(e => e.IdEmpleadoJefeNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(e =>
                e.NumeroEmpleado.ToUpper().Contains(term) ||
                e.Nombre.ToUpper().Contains(term) ||
                e.ApellidoPaterno.ToUpper().Contains(term) ||
                (e.ApellidoMaterno != null && e.ApellidoMaterno.ToUpper().Contains(term)) ||
                e.Curp.ToUpper().Contains(term) ||
                e.Rfc.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus))
        {
            var value = estatus.Trim().ToLowerInvariant();
            query = query.Where(e => e.Estatus == value);
        }

        if (idPuesto.HasValue)
            query = query.Where(e => e.IdPuesto == idPuesto.Value);

        var total = await query.CountAsync(cancellationToken);
        var empleados = await query
            .OrderBy(e => e.ApellidoPaterno)
            .ThenBy(e => e.Nombre)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<EmpleadoDto>
        {
            Items = empleados.Select(MapEmpleado).ToList(),
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<EmpleadoDetalleDto?> GetAsync(int idEmpleado, CancellationToken cancellationToken = default)
    {
        var empleado = await _context.Empleados
            .AsNoTracking()
            .Include(e => e.IdPuestoNavigation)
            .Include(e => e.IdEmpleadoJefeNavigation)
            .FirstOrDefaultAsync(e => e.IdEmpleado == idEmpleado, cancellationToken);

        if (empleado is null)
            return null;

        var especialidades = await _context.EmpleadoEspecialidads
            .AsNoTracking()
            .Include(x => x.IdEspecialidadNavigation)
            .Where(x => x.IdEmpleado == idEmpleado)
            .OrderBy(x => x.IdEspecialidadNavigation.NombreEspecialidad)
            .Select(x => new EmpleadoEspecialidadDto
            {
                IdEmpleado = x.IdEmpleado,
                IdEspecialidad = x.IdEspecialidad,
                NombreEspecialidad = x.IdEspecialidadNavigation.NombreEspecialidad,
                SistemaVehicular = x.IdEspecialidadNavigation.SistemaVehicular,
                NivelDominio = x.NivelDominio,
                AniosExperiencia = x.AniosExperiencia,
                FechaRegistro = x.FechaRegistro
            })
            .ToListAsync(cancellationToken);

        var certificaciones = await _context.CertificacionesEmpleados
            .AsNoTracking()
            .Include(x => x.IdEspecialidadNavigation)
            .Where(x => x.IdEmpleado == idEmpleado)
            .OrderByDescending(x => x.FechaEmision)
            .Select(x => new CertificacionDto
            {
                IdCertificacion = x.IdCertificacion,
                IdEmpleado = x.IdEmpleado,
                IdEspecialidad = x.IdEspecialidad,
                NombreEspecialidad = x.IdEspecialidadNavigation == null
                    ? null : x.IdEspecialidadNavigation.NombreEspecialidad,
                NombreCertificacion = x.NombreCertificacion,
                EntidadEmisora = x.EntidadEmisora,
                Folio = x.Folio,
                FechaEmision = x.FechaEmision,
                FechaVencimiento = x.FechaVencimiento,
                ArchivoUrl = x.ArchivoUrl
            })
            .ToListAsync(cancellationToken);

        var horarios = await _context.HorariosEmpleados
            .AsNoTracking()
            .Include(x => x.IdTurnoNavigation)
            .Where(x => x.IdEmpleado == idEmpleado)
            .OrderBy(x => x.DiaSemana)
            .ThenByDescending(x => x.FechaInicioVigencia)
            .Select(x => new HorarioEmpleadoDto
            {
                IdHorarioEmpleado = x.IdHorarioEmpleado,
                IdEmpleado = x.IdEmpleado,
                IdTurno = x.IdTurno,
                NombreTurno = x.IdTurnoNavigation.NombreTurno,
                HoraInicio = x.IdTurnoNavigation.HoraInicio,
                HoraFin = x.IdTurnoNavigation.HoraFin,
                DiaSemana = x.DiaSemana,
                FechaInicioVigencia = x.FechaInicioVigencia,
                FechaFinVigencia = x.FechaFinVigencia
            })
            .ToListAsync(cancellationToken);

        var asistencias = await _context.Asistencias
            .AsNoTracking()
            .Where(x => x.IdEmpleado == idEmpleado)
            .OrderByDescending(x => x.Fecha)
            .Take(30)
            .Select(x => new AsistenciaDto
            {
                IdAsistencia = x.IdAsistencia,
                IdEmpleado = x.IdEmpleado,
                Fecha = x.Fecha,
                HoraEntrada = x.HoraEntrada,
                HoraSalida = x.HoraSalida,
                MinutosRetardo = x.MinutosRetardo,
                Estatus = x.Estatus,
                Observaciones = x.Observaciones
            })
            .ToListAsync(cancellationToken);

        var vacaciones = await _context.VacacionesEmpleados
            .AsNoTracking()
            .Include(x => x.IdEmpleadoAutorizaNavigation)
            .Where(x => x.IdEmpleado == idEmpleado)
            .OrderByDescending(x => x.FechaSolicitud)
            .Select(x => new VacacionDto
            {
                IdVacacion = x.IdVacacion,
                IdEmpleado = x.IdEmpleado,
                IdEmpleadoAutoriza = x.IdEmpleadoAutoriza,
                NombreAutoriza = x.IdEmpleadoAutorizaNavigation == null
                    ? null
                    : (x.IdEmpleadoAutorizaNavigation.Nombre + " " + x.IdEmpleadoAutorizaNavigation.ApellidoPaterno).Trim(),
                TipoAusencia = x.TipoAusencia,
                FechaInicio = x.FechaInicio,
                FechaFin = x.FechaFin,
                DiasHabiles = x.DiasHabiles,
                Estatus = x.Estatus,
                Motivo = x.Motivo,
                FechaSolicitud = x.FechaSolicitud
            })
            .ToListAsync(cancellationToken);

        return new EmpleadoDetalleDto
        {
            Empleado = MapEmpleado(empleado),
            Especialidades = especialidades,
            Certificaciones = certificaciones,
            Horarios = horarios,
            Asistencias = asistencias,
            Vacaciones = vacaciones
        };
    }

    public async Task<ServiceResult<EmpleadoDto>> CreateAsync(
        EmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateEmpleado(request);
        if (!validation.IsValid)
            return ServiceResult<EmpleadoDto>.Invalid(validation);

        var puesto = await _context.Puestos.AnyAsync(p => p.IdPuesto == request.IdPuesto, cancellationToken);
        if (!puesto)
            return ServiceResult<EmpleadoDto>.NotFound("Puesto no encontrado.");

        if (request.IdEmpleadoJefe.HasValue &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoJefe, cancellationToken))
            return ServiceResult<EmpleadoDto>.NotFound("Empleado jefe no encontrado.");

        var numero = request.NumeroEmpleado.Trim();
        var curp = request.Curp.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var nss = request.Nss.Trim();

        if (await _context.Empleados.AnyAsync(e => e.NumeroEmpleado == numero, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El número de empleado ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.Curp == curp, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("La CURP ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.Rfc == rfc, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El RFC ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.Nss == nss, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El NSS ya existe.");

        var empleado = new Empleado
        {
            IdPuesto = request.IdPuesto,
            IdEmpleadoJefe = request.IdEmpleadoJefe,
            NumeroEmpleado = numero,
            Nombre = request.Nombre.Trim(),
            ApellidoPaterno = request.ApellidoPaterno.Trim(),
            ApellidoMaterno = request.ApellidoMaterno?.Trim(),
            Curp = curp,
            Rfc = rfc,
            Nss = nss,
            FechaNacimiento = request.FechaNacimiento,
            FechaIngreso = request.FechaIngreso,
            SalarioDiario = request.SalarioDiario,
            CorreoInstitucional = request.CorreoInstitucional?.Trim(),
            TelefonoMovil = request.TelefonoMovil?.Trim(),
            Estatus = request.Estatus.Trim().ToLowerInvariant()
        };

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<EmpleadoDto>.Ok((await GetAsync(empleado.IdEmpleado, cancellationToken))!.Empleado);
    }

    public async Task<ServiceResult<EmpleadoDto>> UpdateAsync(
        int idEmpleado, EmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateEmpleado(request);
        if (!validation.IsValid)
            return ServiceResult<EmpleadoDto>.Invalid(validation);

        var empleado = await _context.Empleados.FindAsync(new object[] { idEmpleado }, cancellationToken);
        if (empleado is null)
            return ServiceResult<EmpleadoDto>.NotFound("Empleado no encontrado.");

        if (!await _context.Puestos.AnyAsync(p => p.IdPuesto == request.IdPuesto, cancellationToken))
            return ServiceResult<EmpleadoDto>.NotFound("Puesto no encontrado.");

        if (request.IdEmpleadoJefe == idEmpleado)
            return ServiceResult<EmpleadoDto>.Invalid("Un empleado no puede ser su propio jefe.");
        if (request.IdEmpleadoJefe.HasValue &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoJefe, cancellationToken))
            return ServiceResult<EmpleadoDto>.NotFound("Empleado jefe no encontrado.");

        var numero = request.NumeroEmpleado.Trim();
        var curp = request.Curp.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var nss = request.Nss.Trim();

        if (await _context.Empleados.AnyAsync(e => e.IdEmpleado != idEmpleado && e.NumeroEmpleado == numero, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El número de empleado ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.IdEmpleado != idEmpleado && e.Curp == curp, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("La CURP ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.IdEmpleado != idEmpleado && e.Rfc == rfc, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El RFC ya existe.");
        if (await _context.Empleados.AnyAsync(e => e.IdEmpleado != idEmpleado && e.Nss == nss, cancellationToken))
            return ServiceResult<EmpleadoDto>.Conflict("El NSS ya existe.");

        empleado.IdPuesto = request.IdPuesto;
        empleado.IdEmpleadoJefe = request.IdEmpleadoJefe;
        empleado.NumeroEmpleado = numero;
        empleado.Nombre = request.Nombre.Trim();
        empleado.ApellidoPaterno = request.ApellidoPaterno.Trim();
        empleado.ApellidoMaterno = request.ApellidoMaterno?.Trim();
        empleado.Curp = curp;
        empleado.Rfc = rfc;
        empleado.Nss = nss;
        empleado.FechaNacimiento = request.FechaNacimiento;
        empleado.FechaIngreso = request.FechaIngreso;
        empleado.SalarioDiario = request.SalarioDiario;
        empleado.CorreoInstitucional = request.CorreoInstitucional?.Trim();
        empleado.TelefonoMovil = request.TelefonoMovil?.Trim();
        empleado.Estatus = request.Estatus.Trim().ToLowerInvariant();

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<EmpleadoDto>.Ok((await GetAsync(idEmpleado, cancellationToken))!.Empleado);
    }

    public async Task<ServiceResult<EmpleadoDto>> ChangeStatusAsync(
        int idEmpleado, EmpleadoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateEstatus(request);
        if (!validation.IsValid)
            return ServiceResult<EmpleadoDto>.Invalid(validation);

        var empleado = await _context.Empleados.FindAsync(new object[] { idEmpleado }, cancellationToken);
        if (empleado is null)
            return ServiceResult<EmpleadoDto>.NotFound("Empleado no encontrado.");

        var estatus = request.Estatus.Trim().ToLowerInvariant();
        empleado.Estatus = estatus;
        empleado.FechaBaja = estatus == "baja"
            ? request.FechaBaja ?? DateOnly.FromDateTime(DateTime.UtcNow)
            : null;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<EmpleadoDto>.Ok((await GetAsync(idEmpleado, cancellationToken))!.Empleado);
    }

    public async Task<ServiceResult<EmpleadoEspecialidadDto>> AddEspecialidadAsync(
        int idEmpleado, EmpleadoEspecialidadSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateEspecialidadEmpleado(request);
        if (!validation.IsValid)
            return ServiceResult<EmpleadoEspecialidadDto>.Invalid(validation);

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado, cancellationToken))
            return ServiceResult<EmpleadoEspecialidadDto>.NotFound("Empleado no encontrado.");

        if (!await _context.Especialidades.AnyAsync(e => e.IdEspecialidad == request.IdEspecialidad, cancellationToken))
            return ServiceResult<EmpleadoEspecialidadDto>.NotFound("Especialidad no encontrada.");

        var actual = await _context.EmpleadoEspecialidads.FindAsync(
            new object[] { idEmpleado, request.IdEspecialidad }, cancellationToken);

        if (actual is null)
        {
            actual = new EmpleadoEspecialidad
            {
                IdEmpleado = idEmpleado,
                IdEspecialidad = request.IdEspecialidad,
                NivelDominio = request.NivelDominio.Trim().ToLowerInvariant(),
                AniosExperiencia = request.AniosExperiencia,
                FechaRegistro = DateOnly.FromDateTime(DateTime.UtcNow)
            };
            _context.EmpleadoEspecialidads.Add(actual);
        }
        else
        {
            actual.NivelDominio = request.NivelDominio.Trim().ToLowerInvariant();
            actual.AniosExperiencia = request.AniosExperiencia;
        }

        await _context.SaveChangesAsync(cancellationToken);

        var nombre = await _context.Especialidades
            .Where(e => e.IdEspecialidad == request.IdEspecialidad)
            .Select(e => e.NombreEspecialidad)
            .FirstAsync(cancellationToken);

        return ServiceResult<EmpleadoEspecialidadDto>.Ok(new EmpleadoEspecialidadDto
        {
            IdEmpleado = idEmpleado,
            IdEspecialidad = actual.IdEspecialidad,
            NombreEspecialidad = nombre,
            NivelDominio = actual.NivelDominio,
            AniosExperiencia = actual.AniosExperiencia,
            FechaRegistro = actual.FechaRegistro
        });
    }

    public async Task<ServiceResult<bool>> RemoveEspecialidadAsync(
        int idEmpleado, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var actual = await _context.EmpleadoEspecialidads.FindAsync(
            new object[] { idEmpleado, idEspecialidad }, cancellationToken);
        if (actual is null)
            return ServiceResult<bool>.NotFound("Especialidad del empleado no encontrada.");

        _context.EmpleadoEspecialidads.Remove(actual);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<CertificacionDto>> AddCertificacionAsync(
        int idEmpleado, CertificacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateCertificacion(request);
        if (!validation.IsValid)
            return ServiceResult<CertificacionDto>.Invalid(validation);

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado, cancellationToken))
            return ServiceResult<CertificacionDto>.NotFound("Empleado no encontrado.");

        if (request.IdEspecialidad.HasValue &&
            !await _context.Especialidades.AnyAsync(e => e.IdEspecialidad == request.IdEspecialidad, cancellationToken))
            return ServiceResult<CertificacionDto>.NotFound("Especialidad no encontrada.");

        var certificacion = new CertificacionesEmpleado
        {
            IdEmpleado = idEmpleado,
            IdEspecialidad = request.IdEspecialidad,
            NombreCertificacion = request.NombreCertificacion.Trim(),
            EntidadEmisora = request.EntidadEmisora.Trim(),
            Folio = request.Folio?.Trim(),
            FechaEmision = request.FechaEmision,
            FechaVencimiento = request.FechaVencimiento,
            ArchivoUrl = request.ArchivoUrl?.Trim()
        };

        _context.CertificacionesEmpleados.Add(certificacion);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CertificacionDto>.Ok(new CertificacionDto
        {
            IdCertificacion = certificacion.IdCertificacion,
            IdEmpleado = idEmpleado,
            IdEspecialidad = certificacion.IdEspecialidad,
            NombreCertificacion = certificacion.NombreCertificacion,
            EntidadEmisora = certificacion.EntidadEmisora,
            Folio = certificacion.Folio,
            FechaEmision = certificacion.FechaEmision,
            FechaVencimiento = certificacion.FechaVencimiento,
            ArchivoUrl = certificacion.ArchivoUrl
        });
    }

    public async Task<ServiceResult<bool>> RemoveCertificacionAsync(
        int idEmpleado, int idCertificacion, CancellationToken cancellationToken = default)
    {
        var certificacion = await _context.CertificacionesEmpleados
            .FirstOrDefaultAsync(c => c.IdCertificacion == idCertificacion && c.IdEmpleado == idEmpleado, cancellationToken);
        if (certificacion is null)
            return ServiceResult<bool>.NotFound("Certificación no encontrada.");

        _context.CertificacionesEmpleados.Remove(certificacion);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<HorarioEmpleadoDto>> AddHorarioAsync(
        int idEmpleado, HorarioEmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateHorario(request);
        if (!validation.IsValid)
            return ServiceResult<HorarioEmpleadoDto>.Invalid(validation);

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado, cancellationToken))
            return ServiceResult<HorarioEmpleadoDto>.NotFound("Empleado no encontrado.");

        var turno = await _context.Turnos
            .FirstOrDefaultAsync(t => t.IdTurno == request.IdTurno, cancellationToken);
        if (turno is null)
            return ServiceResult<HorarioEmpleadoDto>.NotFound("Turno no encontrado.");

        var existe = await _context.HorariosEmpleados.AnyAsync(h =>
            h.IdEmpleado == idEmpleado && h.DiaSemana == request.DiaSemana &&
            h.FechaInicioVigencia == request.FechaInicioVigencia, cancellationToken);
        if (existe)
            return ServiceResult<HorarioEmpleadoDto>.Conflict("Ya existe un horario para ese día y fecha de inicio.");

        var horario = new HorariosEmpleado
        {
            IdEmpleado = idEmpleado,
            IdTurno = request.IdTurno,
            DiaSemana = request.DiaSemana,
            FechaInicioVigencia = request.FechaInicioVigencia,
            FechaFinVigencia = request.FechaFinVigencia
        };

        _context.HorariosEmpleados.Add(horario);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<HorarioEmpleadoDto>.Ok(new HorarioEmpleadoDto
        {
            IdHorarioEmpleado = horario.IdHorarioEmpleado,
            IdEmpleado = idEmpleado,
            IdTurno = turno.IdTurno,
            NombreTurno = turno.NombreTurno,
            HoraInicio = turno.HoraInicio,
            HoraFin = turno.HoraFin,
            DiaSemana = horario.DiaSemana,
            FechaInicioVigencia = horario.FechaInicioVigencia,
            FechaFinVigencia = horario.FechaFinVigencia
        });
    }

    public async Task<ServiceResult<bool>> RemoveHorarioAsync(
        int idEmpleado, int idHorario, CancellationToken cancellationToken = default)
    {
        var horario = await _context.HorariosEmpleados
            .FirstOrDefaultAsync(h => h.IdHorarioEmpleado == idHorario && h.IdEmpleado == idEmpleado, cancellationToken);
        if (horario is null)
            return ServiceResult<bool>.NotFound("Horario no encontrado.");

        _context.HorariosEmpleados.Remove(horario);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<AsistenciaDto>> SaveAsistenciaAsync(
        int idEmpleado, AsistenciaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateAsistencia(request);
        if (!validation.IsValid)
            return ServiceResult<AsistenciaDto>.Invalid(validation);

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado, cancellationToken))
            return ServiceResult<AsistenciaDto>.NotFound("Empleado no encontrado.");

        var actual = await _context.Asistencias
            .FirstOrDefaultAsync(a => a.IdEmpleado == idEmpleado && a.Fecha == request.Fecha, cancellationToken);

        if (actual is null)
        {
            actual = new Asistencia
            {
                IdEmpleado = idEmpleado,
                Fecha = request.Fecha
            };
            _context.Asistencias.Add(actual);
        }

        actual.HoraEntrada = request.HoraEntrada;
        actual.HoraSalida = request.HoraSalida;
        actual.MinutosRetardo = request.MinutosRetardo;
        actual.Estatus = request.Estatus.Trim().ToLowerInvariant();
        actual.Observaciones = request.Observaciones?.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<AsistenciaDto>.Ok(new AsistenciaDto
        {
            IdAsistencia = actual.IdAsistencia,
            IdEmpleado = idEmpleado,
            Fecha = actual.Fecha,
            HoraEntrada = actual.HoraEntrada,
            HoraSalida = actual.HoraSalida,
            MinutosRetardo = actual.MinutosRetardo,
            Estatus = actual.Estatus,
            Observaciones = actual.Observaciones
        });
    }

    public async Task<ServiceResult<VacacionDto>> AddVacacionAsync(
        int idEmpleado, VacacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateVacacion(request);
        if (!validation.IsValid)
            return ServiceResult<VacacionDto>.Invalid(validation);

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado, cancellationToken))
            return ServiceResult<VacacionDto>.NotFound("Empleado no encontrado.");

        if (request.IdEmpleadoAutoriza.HasValue &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAutoriza, cancellationToken))
            return ServiceResult<VacacionDto>.NotFound("Empleado autorizador no encontrado.");

        var vacacion = new VacacionesEmpleado
        {
            IdEmpleado = idEmpleado,
            IdEmpleadoAutoriza = request.IdEmpleadoAutoriza,
            TipoAusencia = request.TipoAusencia.Trim().ToLowerInvariant(),
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            DiasHabiles = request.DiasHabiles,
            Estatus = "solicitada",
            Motivo = request.Motivo?.Trim(),
            FechaSolicitud = DateTime.UtcNow
        };

        _context.VacacionesEmpleados.Add(vacacion);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<VacacionDto>.Ok(new VacacionDto
        {
            IdVacacion = vacacion.IdVacacion,
            IdEmpleado = idEmpleado,
            IdEmpleadoAutoriza = vacacion.IdEmpleadoAutoriza,
            TipoAusencia = vacacion.TipoAusencia,
            FechaInicio = vacacion.FechaInicio,
            FechaFin = vacacion.FechaFin,
            DiasHabiles = vacacion.DiasHabiles,
            Estatus = vacacion.Estatus,
            Motivo = vacacion.Motivo,
            FechaSolicitud = vacacion.FechaSolicitud
        });
    }

    public async Task<ServiceResult<VacacionDto>> ChangeVacacionStatusAsync(
        int idEmpleado, int idVacacion, VacacionEstatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateVacacionEstatus(request);
        if (!validation.IsValid)
            return ServiceResult<VacacionDto>.Invalid(validation);

        var vacacion = await _context.VacacionesEmpleados
            .FirstOrDefaultAsync(v => v.IdVacacion == idVacacion && v.IdEmpleado == idEmpleado, cancellationToken);
        if (vacacion is null)
            return ServiceResult<VacacionDto>.NotFound("Solicitud de ausencia no encontrada.");

        var estatus = request.Estatus.Trim().ToLowerInvariant();
        if ((vacacion.Estatus is "aprobada" or "rechazada" or "cancelada") && vacacion.Estatus != estatus)
            return ServiceResult<VacacionDto>.Conflict("La solicitud ya está cerrada.");

        if (estatus == "aprobada" && request.IdEmpleadoAutoriza.HasValue &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAutoriza, cancellationToken))
            return ServiceResult<VacacionDto>.NotFound("Empleado autorizador no encontrado.");

        vacacion.Estatus = estatus;
        vacacion.IdEmpleadoAutoriza = request.IdEmpleadoAutoriza ?? vacacion.IdEmpleadoAutoriza;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<VacacionDto>.Ok(new VacacionDto
        {
            IdVacacion = vacacion.IdVacacion,
            IdEmpleado = idEmpleado,
            IdEmpleadoAutoriza = vacacion.IdEmpleadoAutoriza,
            TipoAusencia = vacacion.TipoAusencia,
            FechaInicio = vacacion.FechaInicio,
            FechaFin = vacacion.FechaFin,
            DiasHabiles = vacacion.DiasHabiles,
            Estatus = vacacion.Estatus,
            Motivo = vacacion.Motivo,
            FechaSolicitud = vacacion.FechaSolicitud
        });
    }

    public async Task<IReadOnlyList<PuestoDto>> GetPuestosAsync(CancellationToken cancellationToken = default)
        => await _context.Puestos
            .AsNoTracking()
            .OrderBy(p => p.NombrePuesto)
            .Select(p => new PuestoDto
            {
                IdPuesto = p.IdPuesto,
                NombrePuesto = p.NombrePuesto,
                Area = p.Area,
                SalarioDiarioMinimo = p.SalarioDiarioMinimo,
                SalarioDiarioMaximo = p.SalarioDiarioMaximo,
                RequiereCertificacion = p.RequiereCertificacion
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<PuestoDto>> CreatePuestoAsync(
        PuestoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidatePuesto(request);
        if (!validation.IsValid)
            return ServiceResult<PuestoDto>.Invalid(validation);

        var nombre = request.NombrePuesto.Trim();
        if (await _context.Puestos.AnyAsync(p => p.NombrePuesto == nombre, cancellationToken))
            return ServiceResult<PuestoDto>.Conflict("El nombre del puesto ya existe.");

        var puesto = new Puesto
        {
            NombrePuesto = nombre,
            Area = request.Area.Trim(),
            SalarioDiarioMinimo = request.SalarioDiarioMinimo,
            SalarioDiarioMaximo = request.SalarioDiarioMaximo,
            RequiereCertificacion = request.RequiereCertificacion
        };

        _context.Puestos.Add(puesto);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<PuestoDto>.Ok(new PuestoDto
        {
            IdPuesto = puesto.IdPuesto,
            NombrePuesto = puesto.NombrePuesto,
            Area = puesto.Area,
            SalarioDiarioMinimo = puesto.SalarioDiarioMinimo,
            SalarioDiarioMaximo = puesto.SalarioDiarioMaximo,
            RequiereCertificacion = puesto.RequiereCertificacion
        });
    }

    public async Task<IReadOnlyList<EspecialidadDto>> GetEspecialidadesAsync(CancellationToken cancellationToken = default)
        => await _context.Especialidades
            .AsNoTracking()
            .OrderBy(e => e.NombreEspecialidad)
            .Select(e => new EspecialidadDto
            {
                IdEspecialidad = e.IdEspecialidad,
                NombreEspecialidad = e.NombreEspecialidad,
                SistemaVehicular = e.SistemaVehicular,
                Descripcion = e.Descripcion
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<EspecialidadDto>> CreateEspecialidadAsync(
        EspecialidadSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateEspecialidad(request);
        if (!validation.IsValid)
            return ServiceResult<EspecialidadDto>.Invalid(validation);

        var nombre = request.NombreEspecialidad.Trim();
        if (await _context.Especialidades.AnyAsync(e => e.NombreEspecialidad == nombre, cancellationToken))
            return ServiceResult<EspecialidadDto>.Conflict("El nombre de la especialidad ya existe.");

        var especialidad = new Especialidade
        {
            NombreEspecialidad = nombre,
            SistemaVehicular = request.SistemaVehicular.Trim(),
            Descripcion = request.Descripcion?.Trim()
        };

        _context.Especialidades.Add(especialidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<EspecialidadDto>.Ok(new EspecialidadDto
        {
            IdEspecialidad = especialidad.IdEspecialidad,
            NombreEspecialidad = especialidad.NombreEspecialidad,
            SistemaVehicular = especialidad.SistemaVehicular,
            Descripcion = especialidad.Descripcion
        });
    }

    public async Task<IReadOnlyList<TurnoDto>> GetTurnosAsync(CancellationToken cancellationToken = default)
        => await _context.Turnos
            .AsNoTracking()
            .OrderBy(t => t.NombreTurno)
            .Select(t => new TurnoDto
            {
                IdTurno = t.IdTurno,
                NombreTurno = t.NombreTurno,
                HoraInicio = t.HoraInicio,
                HoraFin = t.HoraFin,
                MinutosDescanso = t.MinutosDescanso,
                Activo = t.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<TurnoDto>> CreateTurnoAsync(
        TurnoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = EmpleadoValidator.ValidateTurno(request);
        if (!validation.IsValid)
            return ServiceResult<TurnoDto>.Invalid(validation);

        var nombre = request.NombreTurno.Trim();
        if (await _context.Turnos.AnyAsync(t => t.NombreTurno == nombre, cancellationToken))
            return ServiceResult<TurnoDto>.Conflict("El nombre del turno ya existe.");

        var turno = new Turno
        {
            NombreTurno = nombre,
            HoraInicio = request.HoraInicio,
            HoraFin = request.HoraFin,
            MinutosDescanso = request.MinutosDescanso,
            Activo = request.Activo
        };

        _context.Turnos.Add(turno);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<TurnoDto>.Ok(new TurnoDto
        {
            IdTurno = turno.IdTurno,
            NombreTurno = turno.NombreTurno,
            HoraInicio = turno.HoraInicio,
            HoraFin = turno.HoraFin,
            MinutosDescanso = turno.MinutosDescanso,
            Activo = turno.Activo
        });
    }

    private static EmpleadoDto MapEmpleado(Empleado e) => new()
    {
        IdEmpleado = e.IdEmpleado,
        IdPuesto = e.IdPuesto,
        Puesto = e.IdPuestoNavigation.NombrePuesto,
        Area = e.IdPuestoNavigation.Area,
        IdEmpleadoJefe = e.IdEmpleadoJefe,
        NombreJefe = e.IdEmpleadoJefeNavigation is null
            ? null
            : (e.IdEmpleadoJefeNavigation.Nombre + " " + e.IdEmpleadoJefeNavigation.ApellidoPaterno).Trim(),
        NumeroEmpleado = e.NumeroEmpleado,
        Nombre = e.Nombre,
        ApellidoPaterno = e.ApellidoPaterno,
        ApellidoMaterno = e.ApellidoMaterno,
        NombreCompleto = (e.Nombre + " " + e.ApellidoPaterno + " " + (e.ApellidoMaterno ?? "")).Trim(),
        Curp = e.Curp,
        Rfc = e.Rfc,
        Nss = e.Nss,
        FechaNacimiento = e.FechaNacimiento,
        FechaIngreso = e.FechaIngreso,
        FechaBaja = e.FechaBaja,
        SalarioDiario = e.SalarioDiario,
        CorreoInstitucional = e.CorreoInstitucional,
        TelefonoMovil = e.TelefonoMovil,
        Estatus = e.Estatus
    };
}
