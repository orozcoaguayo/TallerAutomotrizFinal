using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

public sealed class ReportesNotificacionesService : IReportesNotificacionesService
{
    private const int MaxPageSize = 100;
    private static readonly string[] CanalesRec = { "sms", "whatsapp", "correo", "llamada" };
    private static readonly string[] EstatusRec = { "programado", "enviado", "fallido", "leido", "cancelado" };
    private static readonly string[] TiposSeg = { "postservicio", "cobranza", "reclamacion", "fidelizacion", "recordatorio" };
    private static readonly string[] CanalesSeg = { "llamada", "whatsapp", "correo", "presencial" };
    private static readonly string[] EstatusSeg = { "abierto", "cerrado", "escalado" };

    private readonly TallerAutomotrizDbContext _context;

    public ReportesNotificacionesService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<IReadOnlyList<ReporteOrdenItemDto>> GetReporteOrdenesAsync(
        DateTime? desde, DateTime? hasta, int? idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var query = _context.OrdenesTrabajos.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(o => o.FechaApertura >= desde.Value);
        if (hasta.HasValue) query = query.Where(o => o.FechaApertura <= hasta.Value);
        if (idEstadoOrden.HasValue) query = query.Where(o => o.IdEstadoOrden == idEstadoOrden.Value);

        return await query
            .OrderByDescending(o => o.FechaApertura)
            .Take(500)
            .Select(o => new ReporteOrdenItemDto
            {
                IdOrdenTrabajo = o.IdOrdenTrabajo,
                FolioOrden = o.FolioOrden,
                FechaApertura = o.FechaApertura,
                FechaCierre = o.FechaCierre,
                Estado = o.IdEstadoOrdenNavigation.NombreEstado,
                TipoOrden = o.TipoOrden,
                Prioridad = o.Prioridad,
                Cliente = o.IdRecepcionNavigation.IdClienteNavigation.NombreRazonSocial,
                VehiculoVin = o.IdRecepcionNavigation.IdVehiculoNavigation.Vin,
                Asesor = (o.IdEmpleadoAsesorNavigation.Nombre + " " + o.IdEmpleadoAsesorNavigation.ApellidoPaterno).Trim(),
                TotalPagado = o.Pagos
                    .Where(p => p.Estatus == "aplicado")
                    .SelectMany(p => p.DetallePagos)
                    .Sum(d => (decimal?)d.Monto) ?? 0m
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ReporteIngresoItemDto>> GetReporteIngresosAsync(
        DateTime? desde, DateTime? hasta, CancellationToken cancellationToken = default)
    {
        var query = _context.Pagos.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(p => p.FechaPago >= desde.Value);
        if (hasta.HasValue) query = query.Where(p => p.FechaPago <= hasta.Value);

        return await query
            .OrderByDescending(p => p.FechaPago)
            .Take(500)
            .Select(p => new ReporteIngresoItemDto
            {
                IdPago = p.IdPago,
                FolioRecibo = p.FolioRecibo,
                FechaPago = p.FechaPago,
                Cliente = p.IdClienteNavigation.NombreRazonSocial,
                FolioOrden = p.IdOrdenTrabajoNavigation.FolioOrden,
                TipoPago = p.TipoPago,
                Estatus = p.Estatus,
                Monto = p.DetallePagos.Sum(d => (decimal?)d.Monto) ?? 0m
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ReporteInventarioItemDto>> GetReporteInventarioAsync(
        bool? soloStockBajo, CancellationToken cancellationToken = default)
    {
        var query = _context.Refacciones.AsNoTracking().Where(r => r.Activo).Select(r => new ReporteInventarioItemDto
        {
            IdRefaccion = r.IdRefaccion,
            Sku = r.Sku,
            NombreRefaccion = r.NombreRefaccion,
            Categoria = r.IdCategoriaRefaccionNavigation.NombreCategoria,
            ExistenciaDisponible = r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m,
            StockMinimo = r.StockMinimo,
            CostoPromedio = r.CostoPromedio,
            ValorInventario = (r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m) * r.CostoPromedio,
            StockBajo = (r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m) <= r.StockMinimo
        });

        if (soloStockBajo == true)
            query = query.Where(x => x.ExistenciaDisponible <= x.StockMinimo);

        return await query.OrderBy(x => x.NombreRefaccion).Take(500).ToListAsync(cancellationToken);
    }

    public async Task<HistorialServicioVehiculoDto?> GetHistorialServicioVehiculoAsync(
        int idVehiculo, CancellationToken cancellationToken = default)
    {
        var vehiculo = await _context.Vehiculos.AsNoTracking()
            .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo, cancellationToken);
        if (vehiculo is null) return null;

        var ordenes = await _context.OrdenesTrabajos.AsNoTracking()
            .Where(o => o.IdRecepcionNavigation.IdVehiculo == idVehiculo)
            .OrderByDescending(o => o.FechaApertura)
            .Select(o => new ReporteOrdenItemDto
            {
                IdOrdenTrabajo = o.IdOrdenTrabajo,
                FolioOrden = o.FolioOrden,
                FechaApertura = o.FechaApertura,
                FechaCierre = o.FechaCierre,
                Estado = o.IdEstadoOrdenNavigation.NombreEstado,
                TipoOrden = o.TipoOrden,
                Prioridad = o.Prioridad,
                Cliente = o.IdRecepcionNavigation.IdClienteNavigation.NombreRazonSocial,
                VehiculoVin = vehiculo.Vin,
                Asesor = (o.IdEmpleadoAsesorNavigation.Nombre + " " + o.IdEmpleadoAsesorNavigation.ApellidoPaterno).Trim(),
                TotalPagado = o.Pagos
                    .Where(p => p.Estatus == "aplicado")
                    .SelectMany(p => p.DetallePagos)
                    .Sum(d => (decimal?)d.Monto) ?? 0m
            })
            .ToListAsync(cancellationToken);

        return new HistorialServicioVehiculoDto
        {
            IdVehiculo = vehiculo.IdVehiculo,
            Vin = vehiculo.Vin,
            Placas = vehiculo.Placas,
            Ordenes = ordenes
        };
    }

    public string BuildCsv<T>(IEnumerable<T> rows, (string Header, Func<T, object?> Getter)[] columns)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Select(c => EscapeCsv(c.Header))));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(",", columns.Select(c => EscapeCsv(FormatValue(c.Getter(row))))));
        }
        return sb.ToString();
    }

    public async Task<PagedResult<RecordatorioDto>> ListRecordatoriosAsync(
        string? estatus, string? canal, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.RecordatoriosClientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(r => r.Estatus == estatus.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(canal))
            query = query.Where(r => r.Canal == canal.Trim().ToLowerInvariant());

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(r => r.FechaProgramada)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(r => new RecordatorioDto
            {
                IdRecordatorio = r.IdRecordatorio,
                IdCliente = r.IdCliente,
                NombreCliente = r.IdClienteNavigation.NombreRazonSocial,
                IdContactoCliente = r.IdContactoCliente,
                ValorContacto = r.IdContactoClienteNavigation.ValorContacto,
                Canal = r.Canal,
                Mensaje = r.Mensaje,
                Estatus = r.Estatus,
                FechaProgramada = r.FechaProgramada,
                FechaEnvio = r.FechaEnvio
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<RecordatorioDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<RecordatorioDto>> CreateRecordatorioAsync(
        RecordatorioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var canal = request.Canal?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!CanalesRec.Contains(canal))
            return ServiceResult<RecordatorioDto>.Invalid("Canal debe ser 'sms', 'whatsapp', 'correo' o 'llamada'.");
        if (string.IsNullOrWhiteSpace(request.Mensaje) || request.Mensaje.Trim().Length > 500)
            return ServiceResult<RecordatorioDto>.Invalid("Mensaje es obligatorio (máx. 500).");
        if (request.IdCliente <= 0 || request.IdContactoCliente <= 0)
            return ServiceResult<RecordatorioDto>.Invalid("Cliente y contacto del cliente son obligatorios.");

        var contacto = await _context.ContactosClientes
            .AsNoTracking()
            .Include(c => c.IdClienteNavigation)
            .FirstOrDefaultAsync(c => c.IdContactoCliente == request.IdContactoCliente && c.IdCliente == request.IdCliente, cancellationToken);
        if (contacto is null)
            return ServiceResult<RecordatorioDto>.NotFound("Contacto de cliente no encontrado para el cliente indicado.");

        var entity = new RecordatoriosCliente
        {
            IdCliente = request.IdCliente,
            IdMantenimiento = request.IdMantenimiento,
            IdContactoCliente = request.IdContactoCliente,
            Canal = canal,
            Mensaje = request.Mensaje.Trim(),
            Estatus = "programado",
            FechaProgramada = request.FechaProgramada == default ? DateTime.UtcNow : request.FechaProgramada
        };
        _context.RecordatoriosClientes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<RecordatorioDto>.Ok(new RecordatorioDto
        {
            IdRecordatorio = entity.IdRecordatorio,
            IdCliente = entity.IdCliente,
            NombreCliente = contacto.IdClienteNavigation.NombreRazonSocial,
            IdContactoCliente = entity.IdContactoCliente,
            ValorContacto = contacto.ValorContacto,
            Canal = entity.Canal,
            Mensaje = entity.Mensaje,
            Estatus = entity.Estatus,
            FechaProgramada = entity.FechaProgramada,
            FechaEnvio = entity.FechaEnvio
        });
    }

    public async Task<ServiceResult<RecordatorioDto>> ChangeRecordatorioEstatusAsync(
        int idRecordatorio, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusRec.Contains(nuevo))
            return ServiceResult<RecordatorioDto>.Invalid("Estatus debe ser 'programado', 'enviado', 'fallido', 'leido' o 'cancelado'.");

        var entity = await _context.RecordatoriosClientes
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdContactoClienteNavigation)
            .FirstOrDefaultAsync(r => r.IdRecordatorio == idRecordatorio, cancellationToken);
        if (entity is null)
            return ServiceResult<RecordatorioDto>.NotFound("Recordatorio no encontrado.");

        entity.Estatus = nuevo;
        if (nuevo == "enviado" && !entity.FechaEnvio.HasValue)
            entity.FechaEnvio = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<RecordatorioDto>.Ok(new RecordatorioDto
        {
            IdRecordatorio = entity.IdRecordatorio,
            IdCliente = entity.IdCliente,
            NombreCliente = entity.IdClienteNavigation.NombreRazonSocial,
            IdContactoCliente = entity.IdContactoCliente,
            ValorContacto = entity.IdContactoClienteNavigation.ValorContacto,
            Canal = entity.Canal,
            Mensaje = entity.Mensaje,
            Estatus = entity.Estatus,
            FechaProgramada = entity.FechaProgramada,
            FechaEnvio = entity.FechaEnvio
        });
    }

    public async Task<PagedResult<SeguimientoDto>> ListSeguimientosAsync(
        string? estatus, string? tipo, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.SeguimientosClientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(s => s.Estatus == estatus.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(s => s.TipoSeguimiento == tipo.Trim().ToLowerInvariant());

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(s => s.FechaContacto)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(s => new SeguimientoDto
            {
                IdSeguimiento = s.IdSeguimiento,
                IdCliente = s.IdCliente,
                NombreCliente = s.IdClienteNavigation.NombreRazonSocial,
                IdEmpleado = s.IdEmpleado,
                NombreEmpleado = (s.IdEmpleadoNavigation.Nombre + " " + s.IdEmpleadoNavigation.ApellidoPaterno).Trim(),
                IdOrdenTrabajo = s.IdOrdenTrabajo,
                FolioOrden = s.IdOrdenTrabajoNavigation == null ? null : s.IdOrdenTrabajoNavigation.FolioOrden,
                TipoSeguimiento = s.TipoSeguimiento,
                Canal = s.Canal,
                Resultado = s.Resultado,
                Estatus = s.Estatus,
                FechaContacto = s.FechaContacto,
                FechaProximoContacto = s.FechaProximoContacto
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<SeguimientoDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<SeguimientoDto>> CreateSeguimientoAsync(
        SeguimientoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoSeguimiento?.Trim().ToLowerInvariant() ?? string.Empty;
        var canal = request.Canal?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposSeg.Contains(tipo))
            return ServiceResult<SeguimientoDto>.Invalid("TipoSeguimiento no válido.");
        if (!CanalesSeg.Contains(canal))
            return ServiceResult<SeguimientoDto>.Invalid("Canal debe ser 'llamada', 'whatsapp', 'correo' o 'presencial'.");

        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.IdCliente == request.IdCliente, cancellationToken);
        if (cliente is null)
            return ServiceResult<SeguimientoDto>.NotFound("Cliente no encontrado.");
        var emp = await _context.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleado && e.Estatus == "activo", cancellationToken);
        if (emp is null)
            return ServiceResult<SeguimientoDto>.Invalid("Empleado no encontrado o inactivo.");

        var entity = new SeguimientosCliente
        {
            IdCliente = request.IdCliente,
            IdEmpleado = request.IdEmpleado,
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            TipoSeguimiento = tipo,
            Canal = canal,
            Resultado = request.Resultado?.Trim(),
            Estatus = "abierto",
            FechaContacto = DateTime.UtcNow,
            FechaProximoContacto = request.FechaProximoContacto
        };
        _context.SeguimientosClientes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<SeguimientoDto>.Ok(new SeguimientoDto
        {
            IdSeguimiento = entity.IdSeguimiento,
            IdCliente = entity.IdCliente,
            NombreCliente = cliente.NombreRazonSocial,
            IdEmpleado = entity.IdEmpleado,
            NombreEmpleado = $"{emp.Nombre} {emp.ApellidoPaterno}".Trim(),
            IdOrdenTrabajo = entity.IdOrdenTrabajo,
            TipoSeguimiento = entity.TipoSeguimiento,
            Canal = entity.Canal,
            Resultado = entity.Resultado,
            Estatus = entity.Estatus,
            FechaContacto = entity.FechaContacto,
            FechaProximoContacto = entity.FechaProximoContacto
        });
    }

    public async Task<ServiceResult<SeguimientoDto>> ChangeSeguimientoEstatusAsync(
        int idSeguimiento, SeguimientoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var nuevo = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusSeg.Contains(nuevo))
            return ServiceResult<SeguimientoDto>.Invalid("Estatus debe ser 'abierto', 'cerrado' o 'escalado'.");

        var entity = await _context.SeguimientosClientes
            .Include(s => s.IdClienteNavigation)
            .Include(s => s.IdEmpleadoNavigation)
            .FirstOrDefaultAsync(s => s.IdSeguimiento == idSeguimiento, cancellationToken);
        if (entity is null)
            return ServiceResult<SeguimientoDto>.NotFound("Seguimiento no encontrado.");

        entity.Estatus = nuevo;
        if (!string.IsNullOrWhiteSpace(request.Resultado))
            entity.Resultado = request.Resultado.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<SeguimientoDto>.Ok(new SeguimientoDto
        {
            IdSeguimiento = entity.IdSeguimiento,
            IdCliente = entity.IdCliente,
            NombreCliente = entity.IdClienteNavigation.NombreRazonSocial,
            IdEmpleado = entity.IdEmpleado,
            NombreEmpleado = $"{entity.IdEmpleadoNavigation.Nombre} {entity.IdEmpleadoNavigation.ApellidoPaterno}".Trim(),
            IdOrdenTrabajo = entity.IdOrdenTrabajo,
            TipoSeguimiento = entity.TipoSeguimiento,
            Canal = entity.Canal,
            Resultado = entity.Resultado,
            Estatus = entity.Estatus,
            FechaContacto = entity.FechaContacto,
            FechaProximoContacto = entity.FechaProximoContacto
        });
    }

    private static string FormatValue(object? val) => val switch
    {
        null => string.Empty,
        DateTime dt => dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        decimal dec => dec.ToString("0.00", CultureInfo.InvariantCulture),
        bool b => b ? "Sí" : "No",
        _ => val.ToString() ?? string.Empty
    };

    private static string EscapeCsv(string value)
    {
        // Previene fórmula CSV injection (=, +, -, @) y escapa comillas/comas.
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@')
            value = "'" + value;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
