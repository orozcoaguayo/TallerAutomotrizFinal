using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Diagnósticos sobre <c>diagnosticos</c>, <c>diagnostico_fallas</c>, <c>resultados_pruebas</c>
/// y <c>observaciones_diagnostico</c>. No modifica el esquema existente.
/// </summary>
public sealed class DiagnosticoService : IDiagnosticoService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public DiagnosticoService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<DiagnosticoDto>> ListAsync(
        int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Diagnosticos
            .AsNoTracking()
            .Include(d => d.IdOrdenTrabajoNavigation)
            .Include(d => d.IdEmpleadoTecnicoNavigation)
            .AsQueryable();

        if (idOrdenTrabajo.HasValue)
            query = query.Where(d => d.IdOrdenTrabajo == idOrdenTrabajo.Value);

        if (!string.IsNullOrWhiteSpace(estatus))
        {
            var value = estatus.Trim().ToLowerInvariant();
            query = query.Where(d => d.Estatus == value);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(d => d.FechaHoraInicio)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(d => new DiagnosticoDto
            {
                IdDiagnostico = d.IdDiagnostico,
                IdOrdenTrabajo = d.IdOrdenTrabajo,
                FolioOrden = d.IdOrdenTrabajoNavigation.FolioOrden,
                IdEmpleadoTecnico = d.IdEmpleadoTecnico,
                NombreTecnico = (d.IdEmpleadoTecnicoNavigation.Nombre + " " +
                                 d.IdEmpleadoTecnicoNavigation.ApellidoPaterno).Trim(),
                FechaHoraInicio = d.FechaHoraInicio,
                FechaHoraFin = d.FechaHoraFin,
                SintomaConfirmado = d.SintomaConfirmado,
                Conclusion = d.Conclusion,
                RequiereReparacion = d.RequiereReparacion,
                Estatus = d.Estatus,
                TotalFallas = d.DiagnosticoFallas.Count,
                TotalResultados = d.ResultadosPruebas.Count
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<DiagnosticoDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<DiagnosticoDetalleDto?> GetAsync(
        int idDiagnostico, CancellationToken cancellationToken = default)
    {
        var diagnostico = await _context.Diagnosticos
            .AsNoTracking()
            .Include(d => d.IdOrdenTrabajoNavigation)
            .Include(d => d.IdEmpleadoTecnicoNavigation)
            .Where(d => d.IdDiagnostico == idDiagnostico)
            .Select(d => new DiagnosticoDto
            {
                IdDiagnostico = d.IdDiagnostico,
                IdOrdenTrabajo = d.IdOrdenTrabajo,
                FolioOrden = d.IdOrdenTrabajoNavigation.FolioOrden,
                IdEmpleadoTecnico = d.IdEmpleadoTecnico,
                NombreTecnico = (d.IdEmpleadoTecnicoNavigation.Nombre + " " +
                                 d.IdEmpleadoTecnicoNavigation.ApellidoPaterno).Trim(),
                FechaHoraInicio = d.FechaHoraInicio,
                FechaHoraFin = d.FechaHoraFin,
                SintomaConfirmado = d.SintomaConfirmado,
                Conclusion = d.Conclusion,
                RequiereReparacion = d.RequiereReparacion,
                Estatus = d.Estatus,
                TotalFallas = d.DiagnosticoFallas.Count,
                TotalResultados = d.ResultadosPruebas.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (diagnostico is null)
            return null;

        var fallas = await _context.DiagnosticoFallas
            .AsNoTracking()
            .Include(f => f.IdFallaNavigation)
            .Where(f => f.IdDiagnostico == idDiagnostico)
            .OrderBy(f => f.PrioridadReparacion)
            .Select(f => new DiagnosticoFallaDto
            {
                IdDiagnosticoFalla = f.IdDiagnosticoFalla,
                IdDiagnostico = f.IdDiagnostico,
                IdFalla = f.IdFalla,
                CodigoFalla = f.IdFallaNavigation.CodigoFalla,
                NombreFalla = f.IdFallaNavigation.NombreFalla,
                SistemaAfectado = f.IdFallaNavigation.SistemaAfectado,
                Severidad = f.IdFallaNavigation.Severidad,
                IdResultadoPrueba = f.IdResultadoPrueba,
                CausaProbable = f.CausaProbable,
                Confirmada = f.Confirmada,
                PrioridadReparacion = f.PrioridadReparacion
            })
            .ToListAsync(cancellationToken);

        var resultados = await _context.ResultadosPruebas
            .AsNoTracking()
            .Include(r => r.IdPruebaDiagnosticoNavigation)
            .Include(r => r.IdUnidadMedidaNavigation)
            .Where(r => r.IdDiagnostico == idDiagnostico)
            .OrderByDescending(r => r.FechaPrueba)
            .Select(r => new ResultadoPruebaDto
            {
                IdResultadoPrueba = r.IdResultadoPrueba,
                IdDiagnostico = r.IdDiagnostico,
                IdPruebaDiagnostico = r.IdPruebaDiagnostico,
                CodigoPrueba = r.IdPruebaDiagnosticoNavigation.CodigoPrueba,
                NombrePrueba = r.IdPruebaDiagnosticoNavigation.NombrePrueba,
                IdUnidadMedida = r.IdUnidadMedida,
                NombreUnidad = r.IdUnidadMedidaNavigation == null
                    ? null : r.IdUnidadMedidaNavigation.NombreUnidad,
                ParametroMedido = r.ParametroMedido,
                ValorMedido = r.ValorMedido,
                RangoMinimo = r.RangoMinimo,
                RangoMaximo = r.RangoMaximo,
                DentroDeRango = r.DentroDeRango,
                Observacion = r.Observacion,
                FechaPrueba = r.FechaPrueba
            })
            .ToListAsync(cancellationToken);

        var observaciones = await _context.ObservacionesDiagnosticos
            .AsNoTracking()
            .Include(o => o.IdEmpleadoNavigation)
            .Where(o => o.IdDiagnostico == idDiagnostico)
            .OrderByDescending(o => o.FechaRegistro)
            .Select(o => new ObservacionDiagnosticoDto
            {
                IdObservacionDiagnostico = o.IdObservacionDiagnostico,
                IdDiagnostico = o.IdDiagnostico,
                IdEmpleado = o.IdEmpleado,
                NombreEmpleado = (o.IdEmpleadoNavigation.Nombre + " " +
                                  o.IdEmpleadoNavigation.ApellidoPaterno).Trim(),
                TipoObservacion = o.TipoObservacion,
                Texto = o.Texto,
                VisibleCliente = o.VisibleCliente,
                FechaRegistro = o.FechaRegistro
            })
            .ToListAsync(cancellationToken);

        var cotizaciones = await _context.Cotizaciones
            .AsNoTracking()
            .Include(c => c.IdOrdenTrabajoNavigation)
            .Include(c => c.IdEmpleadoElaboraNavigation)
            .Where(c => c.IdDiagnostico == idDiagnostico)
            .OrderByDescending(c => c.FechaCreacion)
            .Select(c => new CotizacionResumenDto
            {
                IdCotizacion = c.IdCotizacion,
                IdOrdenTrabajo = c.IdOrdenTrabajo,
                FolioOrden = c.IdOrdenTrabajoNavigation.FolioOrden,
                IdDiagnostico = c.IdDiagnostico,
                IdEmpleadoElabora = c.IdEmpleadoElabora,
                NombreElabora = (c.IdEmpleadoElaboraNavigation.Nombre + " " +
                                 c.IdEmpleadoElaboraNavigation.ApellidoPaterno).Trim(),
                FolioCotizacion = c.FolioCotizacion,
                Estatus = c.Estatus,
                Notas = c.Notas,
                FechaCreacion = c.FechaCreacion,
                UltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (short?)v.NumeroVersion)
                    .FirstOrDefault(),
                TotalUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (decimal?)v.Total)
                    .FirstOrDefault(),
                VigenciaUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (DateOnly?)v.FechaVigencia)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new DiagnosticoDetalleDto
        {
            Diagnostico = diagnostico,
            Fallas = fallas,
            Resultados = resultados,
            Observaciones = observaciones,
            Cotizaciones = cotizaciones
        };
    }

    public async Task<ServiceResult<DiagnosticoDto>> CreateAsync(
        DiagnosticoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateDiagnostico(request);
        if (!validation.IsValid)
            return ServiceResult<DiagnosticoDto>.Invalid(validation);

        if (!await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken))
            return ServiceResult<DiagnosticoDto>.NotFound("Orden de trabajo no encontrada.");

        var tecnico = await _context.Empleados
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleadoTecnico, cancellationToken);
        if (tecnico is null)
            return ServiceResult<DiagnosticoDto>.NotFound("Empleado técnico no encontrado.");
        if (tecnico.Estatus != "activo")
            return ServiceResult<DiagnosticoDto>.Invalid("El técnico debe estar activo.");

        var diagnostico = new Diagnostico
        {
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdEmpleadoTecnico = request.IdEmpleadoTecnico,
            FechaHoraInicio = DateTime.UtcNow,
            SintomaConfirmado = request.SintomaConfirmado.Trim(),
            RequiereReparacion = request.RequiereReparacion,
            Estatus = "en_proceso"
        };

        _context.Diagnosticos.Add(diagnostico);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<DiagnosticoDto>.Ok((await GetAsync(diagnostico.IdDiagnostico, cancellationToken))!.Diagnostico);
    }

    public async Task<ServiceResult<DiagnosticoDto>> UpdateAsync(
        int idDiagnostico, DiagnosticoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateDiagnosticoUpdate(request);
        if (!validation.IsValid)
            return ServiceResult<DiagnosticoDto>.Invalid(validation);

        var diagnostico = await _context.Diagnosticos
            .FirstOrDefaultAsync(d => d.IdDiagnostico == idDiagnostico, cancellationToken);
        if (diagnostico is null)
            return ServiceResult<DiagnosticoDto>.NotFound("Diagnóstico no encontrado.");
        if (diagnostico.Estatus == "cancelado")
            return ServiceResult<DiagnosticoDto>.Conflict("El diagnóstico está cancelado y no puede modificarse.");

        diagnostico.SintomaConfirmado = request.SintomaConfirmado.Trim();
        diagnostico.Conclusion = request.Conclusion?.Trim();
        diagnostico.RequiereReparacion = request.RequiereReparacion;
        if (request.FechaHoraFin.HasValue)
            diagnostico.FechaHoraFin = request.FechaHoraFin.Value;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<DiagnosticoDto>.Ok((await GetAsync(idDiagnostico, cancellationToken))!.Diagnostico);
    }

    public async Task<ServiceResult<DiagnosticoDto>> ChangeStatusAsync(
        int idDiagnostico, DiagnosticoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateDiagnosticoEstatus(request);
        if (!validation.IsValid)
            return ServiceResult<DiagnosticoDto>.Invalid(validation);

        var diagnostico = await _context.Diagnosticos
            .FirstOrDefaultAsync(d => d.IdDiagnostico == idDiagnostico, cancellationToken);
        if (diagnostico is null)
            return ServiceResult<DiagnosticoDto>.NotFound("Diagnóstico no encontrado.");

        var estatus = request.Estatus.Trim().ToLowerInvariant();
        if (diagnostico.Estatus == "cancelado" && estatus != "cancelado")
            return ServiceResult<DiagnosticoDto>.Conflict("Un diagnóstico cancelado no puede reactivarse.");

        diagnostico.Estatus = estatus;
        if (!string.IsNullOrWhiteSpace(request.Conclusion))
            diagnostico.Conclusion = request.Conclusion.Trim();
        if (estatus == "concluido")
            diagnostico.FechaHoraFin ??= DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<DiagnosticoDto>.Ok((await GetAsync(idDiagnostico, cancellationToken))!.Diagnostico);
    }

    public async Task<ServiceResult<DiagnosticoFallaDto>> AddFallaAsync(
        int idDiagnostico, DiagnosticoFallaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateFalla(request);
        if (!validation.IsValid)
            return ServiceResult<DiagnosticoFallaDto>.Invalid(validation);

        var diagnostico = await _context.Diagnosticos
            .FirstOrDefaultAsync(d => d.IdDiagnostico == idDiagnostico, cancellationToken);
        if (diagnostico is null)
            return ServiceResult<DiagnosticoFallaDto>.NotFound("Diagnóstico no encontrado.");
        if (diagnostico.Estatus == "cancelado")
            return ServiceResult<DiagnosticoFallaDto>.Conflict("El diagnóstico está cancelado.");

        var falla = await _context.CatalogoFallas
            .FirstOrDefaultAsync(f => f.IdFalla == request.IdFalla, cancellationToken);
        if (falla is null)
            return ServiceResult<DiagnosticoFallaDto>.NotFound("Falla del catálogo no encontrada.");

        if (await _context.DiagnosticoFallas.AnyAsync(
                f => f.IdDiagnostico == idDiagnostico && f.IdFalla == request.IdFalla, cancellationToken))
            return ServiceResult<DiagnosticoFallaDto>.Conflict("La falla ya está registrada en este diagnóstico.");

        if (request.IdResultadoPrueba.HasValue &&
            !await _context.ResultadosPruebas.AnyAsync(
                r => r.IdResultadoPrueba == request.IdResultadoPrueba && r.IdDiagnostico == idDiagnostico,
                cancellationToken))
            return ServiceResult<DiagnosticoFallaDto>.NotFound("El resultado de prueba no pertenece al diagnóstico.");

        var entidad = new DiagnosticoFalla
        {
            IdDiagnostico = idDiagnostico,
            IdFalla = request.IdFalla,
            IdResultadoPrueba = request.IdResultadoPrueba,
            CausaProbable = request.CausaProbable?.Trim(),
            Confirmada = request.Confirmada,
            PrioridadReparacion = request.PrioridadReparacion
        };

        _context.DiagnosticoFallas.Add(entidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<DiagnosticoFallaDto>.Ok(new DiagnosticoFallaDto
        {
            IdDiagnosticoFalla = entidad.IdDiagnosticoFalla,
            IdDiagnostico = idDiagnostico,
            IdFalla = entidad.IdFalla,
            CodigoFalla = falla.CodigoFalla,
            NombreFalla = falla.NombreFalla,
            SistemaAfectado = falla.SistemaAfectado,
            Severidad = falla.Severidad,
            IdResultadoPrueba = entidad.IdResultadoPrueba,
            CausaProbable = entidad.CausaProbable,
            Confirmada = entidad.Confirmada,
            PrioridadReparacion = entidad.PrioridadReparacion
        });
    }

    public async Task<ServiceResult<bool>> RemoveFallaAsync(
        int idDiagnostico, int idDiagnosticoFalla, CancellationToken cancellationToken = default)
    {
        var entidad = await _context.DiagnosticoFallas
            .FirstOrDefaultAsync(f => f.IdDiagnosticoFalla == idDiagnosticoFalla && f.IdDiagnostico == idDiagnostico,
                cancellationToken);
        if (entidad is null)
            return ServiceResult<bool>.NotFound("Falla del diagnóstico no encontrada.");

        _context.DiagnosticoFallas.Remove(entidad);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<ResultadoPruebaDto>> AddResultadoAsync(
        int idDiagnostico, ResultadoPruebaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateResultado(request);
        if (!validation.IsValid)
            return ServiceResult<ResultadoPruebaDto>.Invalid(validation);

        var diagnostico = await _context.Diagnosticos
            .FirstOrDefaultAsync(d => d.IdDiagnostico == idDiagnostico, cancellationToken);
        if (diagnostico is null)
            return ServiceResult<ResultadoPruebaDto>.NotFound("Diagnóstico no encontrado.");
        if (diagnostico.Estatus == "cancelado")
            return ServiceResult<ResultadoPruebaDto>.Conflict("El diagnóstico está cancelado.");

        var prueba = await _context.DiagnosticoPruebas
            .FirstOrDefaultAsync(p => p.IdPruebaDiagnostico == request.IdPruebaDiagnostico, cancellationToken);
        if (prueba is null)
            return ServiceResult<ResultadoPruebaDto>.NotFound("Prueba de diagnóstico no encontrada.");

        if (request.IdUnidadMedida.HasValue &&
            !await _context.UnidadesMedida.AnyAsync(u => u.IdUnidadMedida == request.IdUnidadMedida, cancellationToken))
            return ServiceResult<ResultadoPruebaDto>.NotFound("Unidad de medida no encontrada.");

        bool? dentroDeRango = request.DentroDeRango;
        if (request.ValorMedido.HasValue && request.RangoMinimo.HasValue && request.RangoMaximo.HasValue)
            dentroDeRango = request.ValorMedido >= request.RangoMinimo && request.ValorMedido <= request.RangoMaximo;

        var entidad = new ResultadosPrueba
        {
            IdDiagnostico = idDiagnostico,
            IdPruebaDiagnostico = request.IdPruebaDiagnostico,
            IdUnidadMedida = request.IdUnidadMedida,
            ParametroMedido = request.ParametroMedido.Trim(),
            ValorMedido = request.ValorMedido,
            RangoMinimo = request.RangoMinimo,
            RangoMaximo = request.RangoMaximo,
            DentroDeRango = dentroDeRango,
            Observacion = request.Observacion?.Trim(),
            FechaPrueba = DateTime.UtcNow
        };

        _context.ResultadosPruebas.Add(entidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<ResultadoPruebaDto>.Ok(new ResultadoPruebaDto
        {
            IdResultadoPrueba = entidad.IdResultadoPrueba,
            IdDiagnostico = idDiagnostico,
            IdPruebaDiagnostico = entidad.IdPruebaDiagnostico,
            CodigoPrueba = prueba.CodigoPrueba,
            NombrePrueba = prueba.NombrePrueba,
            IdUnidadMedida = entidad.IdUnidadMedida,
            ParametroMedido = entidad.ParametroMedido,
            ValorMedido = entidad.ValorMedido,
            RangoMinimo = entidad.RangoMinimo,
            RangoMaximo = entidad.RangoMaximo,
            DentroDeRango = entidad.DentroDeRango,
            Observacion = entidad.Observacion,
            FechaPrueba = entidad.FechaPrueba
        });
    }

    public async Task<ServiceResult<bool>> RemoveResultadoAsync(
        int idDiagnostico, int idResultadoPrueba, CancellationToken cancellationToken = default)
    {
        var entidad = await _context.ResultadosPruebas
            .FirstOrDefaultAsync(r => r.IdResultadoPrueba == idResultadoPrueba && r.IdDiagnostico == idDiagnostico,
                cancellationToken);
        if (entidad is null)
            return ServiceResult<bool>.NotFound("Resultado de prueba no encontrado.");

        var usado = await _context.DiagnosticoFallas
            .AnyAsync(f => f.IdResultadoPrueba == idResultadoPrueba, cancellationToken);
        if (usado)
            return ServiceResult<bool>.Conflict("El resultado está asociado a una falla del diagnóstico.");

        _context.ResultadosPruebas.Remove(entidad);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<ObservacionDiagnosticoDto>> AddObservacionAsync(
        int idDiagnostico, ObservacionDiagnosticoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateObservacion(request);
        if (!validation.IsValid)
            return ServiceResult<ObservacionDiagnosticoDto>.Invalid(validation);

        if (!await _context.Diagnosticos.AnyAsync(d => d.IdDiagnostico == idDiagnostico, cancellationToken))
            return ServiceResult<ObservacionDiagnosticoDto>.NotFound("Diagnóstico no encontrado.");

        var empleado = await _context.Empleados
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleado, cancellationToken);
        if (empleado is null)
            return ServiceResult<ObservacionDiagnosticoDto>.NotFound("Empleado no encontrado.");

        var entidad = new ObservacionesDiagnostico
        {
            IdDiagnostico = idDiagnostico,
            IdEmpleado = request.IdEmpleado,
            TipoObservacion = request.TipoObservacion.Trim().ToLowerInvariant(),
            Texto = request.Texto.Trim(),
            VisibleCliente = request.VisibleCliente,
            FechaRegistro = DateTime.UtcNow
        };

        _context.ObservacionesDiagnosticos.Add(entidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<ObservacionDiagnosticoDto>.Ok(new ObservacionDiagnosticoDto
        {
            IdObservacionDiagnostico = entidad.IdObservacionDiagnostico,
            IdDiagnostico = idDiagnostico,
            IdEmpleado = entidad.IdEmpleado,
            NombreEmpleado = (empleado.Nombre + " " + empleado.ApellidoPaterno).Trim(),
            TipoObservacion = entidad.TipoObservacion,
            Texto = entidad.Texto,
            VisibleCliente = entidad.VisibleCliente,
            FechaRegistro = entidad.FechaRegistro
        });
    }

    public async Task<ServiceResult<bool>> RemoveObservacionAsync(
        int idDiagnostico, int idObservacion, CancellationToken cancellationToken = default)
    {
        var entidad = await _context.ObservacionesDiagnosticos
            .FirstOrDefaultAsync(o => o.IdObservacionDiagnostico == idObservacion && o.IdDiagnostico == idDiagnostico,
                cancellationToken);
        if (entidad is null)
            return ServiceResult<bool>.NotFound("Observación no encontrada.");

        _context.ObservacionesDiagnosticos.Remove(entidad);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<IReadOnlyList<CatalogoFallaDto>> GetCatalogoFallasAsync(
        CancellationToken cancellationToken = default)
        => await _context.CatalogoFallas
            .AsNoTracking()
            .OrderBy(f => f.CodigoFalla)
            .Select(f => new CatalogoFallaDto
            {
                IdFalla = f.IdFalla,
                CodigoFalla = f.CodigoFalla,
                NombreFalla = f.NombreFalla,
                SistemaAfectado = f.SistemaAfectado,
                Severidad = f.Severidad,
                EsCodigoDtc = f.EsCodigoDtc,
                Descripcion = f.Descripcion
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<CatalogoFallaDto>> CreateCatalogoFallaAsync(
        CatalogoFallaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidateCatalogoFalla(request);
        if (!validation.IsValid)
            return ServiceResult<CatalogoFallaDto>.Invalid(validation);

        var codigo = request.CodigoFalla.Trim().ToUpperInvariant();
        if (await _context.CatalogoFallas.AnyAsync(f => f.CodigoFalla == codigo, cancellationToken))
            return ServiceResult<CatalogoFallaDto>.Conflict("El código de falla ya existe.");

        var entidad = new CatalogoFalla
        {
            CodigoFalla = codigo,
            NombreFalla = request.NombreFalla.Trim(),
            SistemaAfectado = request.SistemaAfectado.Trim().ToLowerInvariant(),
            Severidad = request.Severidad.Trim().ToLowerInvariant(),
            EsCodigoDtc = request.EsCodigoDtc,
            Descripcion = request.Descripcion?.Trim()
        };

        _context.CatalogoFallas.Add(entidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CatalogoFallaDto>.Ok(new CatalogoFallaDto
        {
            IdFalla = entidad.IdFalla,
            CodigoFalla = entidad.CodigoFalla,
            NombreFalla = entidad.NombreFalla,
            SistemaAfectado = entidad.SistemaAfectado,
            Severidad = entidad.Severidad,
            EsCodigoDtc = entidad.EsCodigoDtc,
            Descripcion = entidad.Descripcion
        });
    }

    public async Task<IReadOnlyList<PruebaDiagnosticoDto>> GetPruebasAsync(
        CancellationToken cancellationToken = default)
        => await _context.DiagnosticoPruebas
            .AsNoTracking()
            .OrderBy(p => p.CodigoPrueba)
            .Select(p => new PruebaDiagnosticoDto
            {
                IdPruebaDiagnostico = p.IdPruebaDiagnostico,
                CodigoPrueba = p.CodigoPrueba,
                NombrePrueba = p.NombrePrueba,
                SistemaVehicular = p.SistemaVehicular,
                Procedimiento = p.Procedimiento,
                EquipoRequerido = p.EquipoRequerido,
                DuracionEstimadaMin = p.DuracionEstimadaMin,
                Activo = p.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<PruebaDiagnosticoDto>> CreatePruebaAsync(
        PruebaDiagnosticoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = DiagnosticoValidator.ValidatePrueba(request);
        if (!validation.IsValid)
            return ServiceResult<PruebaDiagnosticoDto>.Invalid(validation);

        var codigo = request.CodigoPrueba.Trim().ToUpperInvariant();
        if (await _context.DiagnosticoPruebas.AnyAsync(p => p.CodigoPrueba == codigo, cancellationToken))
            return ServiceResult<PruebaDiagnosticoDto>.Conflict("El código de prueba ya existe.");

        var entidad = new DiagnosticoPrueba
        {
            CodigoPrueba = codigo,
            NombrePrueba = request.NombrePrueba.Trim(),
            SistemaVehicular = request.SistemaVehicular.Trim(),
            Procedimiento = request.Procedimiento?.Trim(),
            EquipoRequerido = request.EquipoRequerido?.Trim(),
            DuracionEstimadaMin = request.DuracionEstimadaMin,
            Activo = request.Activo
        };

        _context.DiagnosticoPruebas.Add(entidad);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<PruebaDiagnosticoDto>.Ok(new PruebaDiagnosticoDto
        {
            IdPruebaDiagnostico = entidad.IdPruebaDiagnostico,
            CodigoPrueba = entidad.CodigoPrueba,
            NombrePrueba = entidad.NombrePrueba,
            SistemaVehicular = entidad.SistemaVehicular,
            Procedimiento = entidad.Procedimiento,
            EquipoRequerido = entidad.EquipoRequerido,
            DuracionEstimadaMin = entidad.DuracionEstimadaMin,
            Activo = entidad.Activo
        });
    }

    public async Task<IReadOnlyList<UnidadMedidaDto>> GetUnidadesMedidaAsync(
        CancellationToken cancellationToken = default)
        => await _context.UnidadesMedida
            .AsNoTracking()
            .OrderBy(u => u.NombreUnidad)
            .Select(u => new UnidadMedidaDto
            {
                IdUnidadMedida = u.IdUnidadMedida,
                ClaveUnidad = u.ClaveUnidad,
                NombreUnidad = u.NombreUnidad,
                TipoMagnitud = u.TipoMagnitud
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ImpuestoDto>> GetImpuestosAsync(
        CancellationToken cancellationToken = default)
        => await _context.Impuestos
            .AsNoTracking()
            .OrderBy(i => i.NombreImpuesto)
            .Select(i => new ImpuestoDto
            {
                IdImpuesto = i.IdImpuesto,
                NombreImpuesto = i.NombreImpuesto,
                TipoFactor = i.TipoFactor,
                Tasa = i.Tasa,
                AplicaA = i.AplicaA,
                Activo = i.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ServicioCatalogoDto>> GetServiciosAsync(
        CancellationToken cancellationToken = default)
        => await _context.CatalogoServicios
            .AsNoTracking()
            .Include(s => s.IdImpuestoNavigation)
            .OrderBy(s => s.NombreServicio)
            .Select(s => new ServicioCatalogoDto
            {
                IdServicio = s.IdServicio,
                CodigoServicio = s.CodigoServicio,
                NombreServicio = s.NombreServicio,
                PrecioBase = s.PrecioBase,
                IdImpuesto = s.IdImpuesto,
                NombreImpuesto = s.IdImpuestoNavigation.NombreImpuesto,
                TasaImpuesto = s.IdImpuestoNavigation.Tasa,
                Activo = s.Activo
            })
            .ToListAsync(cancellationToken);
}
