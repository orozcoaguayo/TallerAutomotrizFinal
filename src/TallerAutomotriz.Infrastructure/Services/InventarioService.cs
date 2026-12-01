using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Módulos de Refacciones e Inventario: catálogo de refacciones, existencias por ubicación
/// y movimientos atómicos (entradas, salidas a orden de trabajo, ajustes y traspasos).
/// </summary>
public sealed class InventarioService : IInventarioService
{
    private const int MaxPageSize = 100;
    private static readonly string[] TiposMovimiento =
    {
        "entrada_compra", "salida_orden", "ajuste_entrada", "ajuste_salida",
        "traspaso", "devolucion_proveedor", "devolucion_cliente"
    };

    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public InventarioService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<PagedResult<RefaccionDto>> ListRefaccionesAsync(
        string? texto, bool? activo, bool? soloStockBajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Refacciones.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(r =>
                r.Sku.ToUpper().Contains(term) ||
                r.NombreRefaccion.ToUpper().Contains(term) ||
                (r.Fabricante != null && r.Fabricante.ToUpper().Contains(term)));
        }

        if (activo.HasValue)
            query = query.Where(r => r.Activo == activo.Value);

        var projected = query.Select(r => new RefaccionDto
        {
            IdRefaccion = r.IdRefaccion,
            IdCategoriaRefaccion = r.IdCategoriaRefaccion,
            NombreCategoria = r.IdCategoriaRefaccionNavigation.NombreCategoria,
            IdUnidadMedida = r.IdUnidadMedida,
            ClaveUnidad = r.IdUnidadMedidaNavigation.ClaveUnidad,
            IdImpuesto = r.IdImpuesto,
            NombreImpuesto = r.IdImpuestoNavigation.NombreImpuesto,
            Sku = r.Sku,
            NumeroParteFabricante = r.NumeroParteFabricante,
            NombreRefaccion = r.NombreRefaccion,
            Fabricante = r.Fabricante,
            CostoPromedio = r.CostoPromedio,
            PrecioVenta = r.PrecioVenta,
            StockMinimo = r.StockMinimo,
            StockMaximo = r.StockMaximo,
            Activo = r.Activo,
            ExistenciaTotal = r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m,
            StockBajo = (r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m) <= r.StockMinimo
        });

        if (soloStockBajo == true)
            projected = projected.Where(r => r.ExistenciaTotal <= r.StockMinimo);

        var total = await projected.CountAsync(cancellationToken);
        var items = await projected
            .OrderBy(r => r.NombreRefaccion)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<RefaccionDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<RefaccionDto?> GetRefaccionAsync(int idRefaccion, CancellationToken cancellationToken = default)
        => await _context.Refacciones
            .AsNoTracking()
            .Where(r => r.IdRefaccion == idRefaccion)
            .Select(r => new RefaccionDto
            {
                IdRefaccion = r.IdRefaccion,
                IdCategoriaRefaccion = r.IdCategoriaRefaccion,
                NombreCategoria = r.IdCategoriaRefaccionNavigation.NombreCategoria,
                IdUnidadMedida = r.IdUnidadMedida,
                ClaveUnidad = r.IdUnidadMedidaNavigation.ClaveUnidad,
                IdImpuesto = r.IdImpuesto,
                NombreImpuesto = r.IdImpuestoNavigation.NombreImpuesto,
                Sku = r.Sku,
                NumeroParteFabricante = r.NumeroParteFabricante,
                NombreRefaccion = r.NombreRefaccion,
                Fabricante = r.Fabricante,
                CostoPromedio = r.CostoPromedio,
                PrecioVenta = r.PrecioVenta,
                StockMinimo = r.StockMinimo,
                StockMaximo = r.StockMaximo,
                Activo = r.Activo,
                ExistenciaTotal = r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m,
                StockBajo = (r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m) <= r.StockMinimo
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<RefaccionDto>> CreateRefaccionAsync(
        RefaccionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateRefaccion(request);
        if (!validation.IsValid)
            return ServiceResult<RefaccionDto>.Invalid(validation);

        var sku = request.Sku.Trim().ToUpperInvariant();
        if (await _context.Refacciones.AnyAsync(r => r.Sku.ToUpper() == sku, cancellationToken))
            return ServiceResult<RefaccionDto>.Conflict("Ya existe una refacción con ese SKU.");

        if (!await _context.CategoriasRefaccions.AnyAsync(c => c.IdCategoriaRefaccion == request.IdCategoriaRefaccion, cancellationToken))
            return ServiceResult<RefaccionDto>.Invalid("Categoría de refacción no encontrada.");
        if (!await _context.UnidadesMedida.AnyAsync(u => u.IdUnidadMedida == request.IdUnidadMedida, cancellationToken))
            return ServiceResult<RefaccionDto>.Invalid("Unidad de medida no encontrada.");
        if (!await _context.Impuestos.AnyAsync(i => i.IdImpuesto == request.IdImpuesto, cancellationToken))
            return ServiceResult<RefaccionDto>.Invalid("Impuesto no encontrado.");

        var entity = new Refaccione
        {
            IdCategoriaRefaccion = request.IdCategoriaRefaccion,
            IdUnidadMedida = request.IdUnidadMedida,
            IdImpuesto = request.IdImpuesto,
            Sku = sku,
            NumeroParteFabricante = request.NumeroParteFabricante?.Trim(),
            NombreRefaccion = request.NombreRefaccion.Trim(),
            Fabricante = request.Fabricante?.Trim(),
            CostoPromedio = request.CostoPromedio,
            PrecioVenta = request.PrecioVenta,
            StockMinimo = request.StockMinimo,
            StockMaximo = request.StockMaximo,
            Activo = true
        };

        _context.Refacciones.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("refacciones", entity.IdRefaccion.ToString(), "INSERT", null,
            new { entity.Sku, entity.NombreRefaccion, entity.PrecioVenta }, cancellationToken: cancellationToken);

        return ServiceResult<RefaccionDto>.Ok((await GetRefaccionAsync(entity.IdRefaccion, cancellationToken))!);
    }

    public async Task<ServiceResult<RefaccionDto>> UpdateRefaccionAsync(
        int idRefaccion, RefaccionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateRefaccion(request);
        if (!validation.IsValid)
            return ServiceResult<RefaccionDto>.Invalid(validation);

        var entity = await _context.Refacciones.FindAsync(new object[] { idRefaccion }, cancellationToken);
        if (entity is null)
            return ServiceResult<RefaccionDto>.NotFound("Refacción no encontrada.");

        var sku = request.Sku.Trim().ToUpperInvariant();
        if (await _context.Refacciones.AnyAsync(r => r.IdRefaccion != idRefaccion && r.Sku.ToUpper() == sku, cancellationToken))
            return ServiceResult<RefaccionDto>.Conflict("Otra refacción ya tiene ese SKU.");

        var antes = new { entity.Sku, entity.NombreRefaccion, entity.PrecioVenta, entity.StockMinimo };

        entity.IdCategoriaRefaccion = request.IdCategoriaRefaccion;
        entity.IdUnidadMedida = request.IdUnidadMedida;
        entity.IdImpuesto = request.IdImpuesto;
        entity.Sku = sku;
        entity.NumeroParteFabricante = request.NumeroParteFabricante?.Trim();
        entity.NombreRefaccion = request.NombreRefaccion.Trim();
        entity.Fabricante = request.Fabricante?.Trim();
        entity.CostoPromedio = request.CostoPromedio;
        entity.PrecioVenta = request.PrecioVenta;
        entity.StockMinimo = request.StockMinimo;
        entity.StockMaximo = request.StockMaximo;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("refacciones", idRefaccion.ToString(), "UPDATE", antes,
            new { entity.Sku, entity.NombreRefaccion, entity.PrecioVenta, entity.StockMinimo }, cancellationToken: cancellationToken);

        return ServiceResult<RefaccionDto>.Ok((await GetRefaccionAsync(idRefaccion, cancellationToken))!);
    }

    public async Task<ServiceResult<bool>> SetRefaccionActivoAsync(
        int idRefaccion, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Refacciones.FindAsync(new object[] { idRefaccion }, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Refacción no encontrada.");

        entity.Activo = activo;
        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("refacciones", idRefaccion.ToString(), "UPDATE", null, new { entity.Activo }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<PagedResult<ExistenciaDto>> ListExistenciasAsync(
        string? texto, int? idAlmacen, bool? soloStockBajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Existencias.AsNoTracking().AsQueryable();

        if (idAlmacen.HasValue)
            query = query.Where(e => e.IdUbicacionNavigation.IdAlmacen == idAlmacen.Value);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(e =>
                e.IdRefaccionNavigation.Sku.ToUpper().Contains(term) ||
                e.IdRefaccionNavigation.NombreRefaccion.ToUpper().Contains(term) ||
                e.IdUbicacionNavigation.CodigoUbicacion.ToUpper().Contains(term));
        }

        if (soloStockBajo == true)
            query = query.Where(e => (e.CantidadDisponible - e.CantidadReservada) <= e.IdRefaccionNavigation.StockMinimo);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(e => e.IdRefaccionNavigation.NombreRefaccion)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(e => new ExistenciaDto
            {
                IdExistencia = e.IdExistencia,
                IdRefaccion = e.IdRefaccion,
                Sku = e.IdRefaccionNavigation.Sku,
                NombreRefaccion = e.IdRefaccionNavigation.NombreRefaccion,
                IdUbicacion = e.IdUbicacion,
                CodigoUbicacion = e.IdUbicacionNavigation.CodigoUbicacion,
                IdAlmacen = e.IdUbicacionNavigation.IdAlmacen,
                NombreAlmacen = e.IdUbicacionNavigation.IdAlmacenNavigation.NombreAlmacen,
                CantidadDisponible = e.CantidadDisponible,
                CantidadReservada = e.CantidadReservada,
                StockMinimo = e.IdRefaccionNavigation.StockMinimo,
                FechaUltimoMovimiento = e.FechaUltimoMovimiento
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<ExistenciaDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<PagedResult<MovimientoInventarioDto>> ListMovimientosAsync(
        string? tipoMovimiento, int? idOrdenTrabajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.MovimientosInventarios.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(tipoMovimiento))
            query = query.Where(m => m.TipoMovimiento == tipoMovimiento.Trim().ToLowerInvariant());

        if (idOrdenTrabajo.HasValue)
            query = query.Where(m => m.IdOrdenTrabajo == idOrdenTrabajo.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.FechaMovimiento)
            .ThenByDescending(m => m.IdMovimiento)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(m => new MovimientoInventarioDto
            {
                IdMovimiento = m.IdMovimiento,
                IdAlmacenOrigen = m.IdAlmacenOrigen,
                NombreAlmacenOrigen = m.IdAlmacenOrigenNavigation == null ? null : m.IdAlmacenOrigenNavigation.NombreAlmacen,
                IdAlmacenDestino = m.IdAlmacenDestino,
                NombreAlmacenDestino = m.IdAlmacenDestinoNavigation == null ? null : m.IdAlmacenDestinoNavigation.NombreAlmacen,
                IdOrdenTrabajo = m.IdOrdenTrabajo,
                FolioOrden = m.IdOrdenTrabajoNavigation == null ? null : m.IdOrdenTrabajoNavigation.FolioOrden,
                IdRecepcionCompra = m.IdRecepcionCompra,
                IdEmpleadoResponsable = m.IdEmpleadoResponsable,
                NombreEmpleado = (m.IdEmpleadoResponsableNavigation.Nombre + " " + m.IdEmpleadoResponsableNavigation.ApellidoPaterno).Trim(),
                TipoMovimiento = m.TipoMovimiento,
                FechaMovimiento = m.FechaMovimiento,
                Observaciones = m.Observaciones,
                Detalles = m.DetalleMovimientos.Select(d => new DetalleMovimientoDto
                {
                    IdDetalleMovimiento = d.IdDetalleMovimiento,
                    IdRefaccion = d.IdRefaccion,
                    Sku = d.IdRefaccionNavigation.Sku,
                    NombreRefaccion = d.IdRefaccionNavigation.NombreRefaccion,
                    IdUbicacionOrigen = d.IdUbicacionOrigen,
                    IdUbicacionDestino = d.IdUbicacionDestino,
                    Cantidad = d.Cantidad,
                    CostoUnitario = d.CostoUnitario,
                    Lote = d.Lote
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<MovimientoInventarioDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<MovimientoInventarioDto>> CreateMovimientoAsync(
        MovimientoInventarioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoMovimiento?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposMovimiento.Contains(tipo))
            return ServiceResult<MovimientoInventarioDto>.Invalid("TipoMovimiento no válido.");
        if (request.IdEmpleadoResponsable <= 0)
            return ServiceResult<MovimientoInventarioDto>.Invalid("IdEmpleadoResponsable es obligatorio.");
        if (request.Detalles is null || request.Detalles.Count == 0)
            return ServiceResult<MovimientoInventarioDto>.Invalid("Debe incluir al menos un detalle de refacción.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoResponsable && e.Estatus == "activo", cancellationToken))
            return ServiceResult<MovimientoInventarioDto>.Invalid("Empleado responsable no encontrado o inactivo.");

        if (tipo == "salida_orden" && (!request.IdOrdenTrabajo.HasValue ||
            !await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo.Value, cancellationToken)))
            return ServiceResult<MovimientoInventarioDto>.Invalid("Para 'salida_orden' debe indicar una orden de trabajo válida.");

        var esEntrada = tipo is "entrada_compra" or "ajuste_entrada" or "devolucion_cliente";
        var esSalida = tipo is "salida_orden" or "ajuste_salida" or "devolucion_proveedor";
        var esTraspaso = tipo == "traspaso";
        var ahora = DateTime.UtcNow;

        var mov = new MovimientosInventario
        {
            IdAlmacenOrigen = request.IdAlmacenOrigen,
            IdAlmacenDestino = request.IdAlmacenDestino,
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdEmpleadoResponsable = request.IdEmpleadoResponsable,
            TipoMovimiento = tipo,
            FechaMovimiento = ahora,
            Observaciones = request.Observaciones?.Trim()
        };

        foreach (var item in request.Detalles)
        {
            if (item.Cantidad <= 0 || item.CostoUnitario < 0)
                return ServiceResult<MovimientoInventarioDto>.Invalid("Cantidad debe ser > 0 y CostoUnitario >= 0.");

            var refaccion = await _context.Refacciones.FindAsync(new object[] { item.IdRefaccion }, cancellationToken);
            if (refaccion is null)
                return ServiceResult<MovimientoInventarioDto>.NotFound($"Refacción {item.IdRefaccion} no encontrada.");

            if (esSalida || esTraspaso)
            {
                if (!item.IdUbicacionOrigen.HasValue)
                    return ServiceResult<MovimientoInventarioDto>.Invalid("IdUbicacionOrigen es obligatorio para salidas o traspasos.");

                var exOrigen = await _context.Existencias
                    .FirstOrDefaultAsync(e => e.IdRefaccion == item.IdRefaccion && e.IdUbicacion == item.IdUbicacionOrigen.Value, cancellationToken);

                if (exOrigen is null || (exOrigen.CantidadDisponible - exOrigen.CantidadReservada) < item.Cantidad)
                    return ServiceResult<MovimientoInventarioDto>.Conflict($"Existencia insuficiente para la refacción '{refaccion.NombreRefaccion}'.");

                exOrigen.CantidadDisponible -= item.Cantidad;
                exOrigen.FechaUltimoMovimiento = ahora;
            }

            if (esEntrada || esTraspaso)
            {
                if (!item.IdUbicacionDestino.HasValue)
                    return ServiceResult<MovimientoInventarioDto>.Invalid("IdUbicacionDestino es obligatorio para entradas o traspasos.");

                if (!await _context.UbicacionesAlmacens.AnyAsync(u => u.IdUbicacion == item.IdUbicacionDestino.Value, cancellationToken))
                    return ServiceResult<MovimientoInventarioDto>.NotFound("Ubicación destino no encontrada.");

                var exDestino = await _context.Existencias
                    .FirstOrDefaultAsync(e => e.IdRefaccion == item.IdRefaccion && e.IdUbicacion == item.IdUbicacionDestino.Value, cancellationToken);

                if (exDestino is null)
                {
                    _context.Existencias.Add(new Existencia
                    {
                        IdRefaccion = item.IdRefaccion,
                        IdUbicacion = item.IdUbicacionDestino.Value,
                        CantidadDisponible = item.Cantidad,
                        CantidadReservada = 0m,
                        FechaUltimoMovimiento = ahora
                    });
                }
                else
                {
                    exDestino.CantidadDisponible += item.Cantidad;
                    exDestino.FechaUltimoMovimiento = ahora;
                }
            }

            mov.DetalleMovimientos.Add(new DetalleMovimiento
            {
                IdRefaccion = item.IdRefaccion,
                IdUbicacionOrigen = item.IdUbicacionOrigen,
                IdUbicacionDestino = item.IdUbicacionDestino,
                IdTarea = item.IdTarea,
                Cantidad = item.Cantidad,
                CostoUnitario = item.CostoUnitario > 0 ? item.CostoUnitario : refaccion.CostoPromedio,
                Lote = item.Lote?.Trim()
            });
        }

        _context.MovimientosInventarios.Add(mov);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("movimientos_inventario", mov.IdMovimiento.ToString(), "INSERT", null,
            new { mov.TipoMovimiento, mov.IdOrdenTrabajo, Lineas = mov.DetalleMovimientos.Count }, cancellationToken: cancellationToken);

        var lista = await ListMovimientosAsync(null, null, 1, 1, cancellationToken);
        var created = lista.Items.FirstOrDefault(x => x.IdMovimiento == mov.IdMovimiento)
            ?? new MovimientoInventarioDto { IdMovimiento = mov.IdMovimiento, TipoMovimiento = mov.TipoMovimiento, FechaMovimiento = mov.FechaMovimiento };

        return ServiceResult<MovimientoInventarioDto>.Ok(created);
    }

    public async Task<IReadOnlyList<CategoriaRefaccionDto>> GetCategoriasAsync(CancellationToken cancellationToken = default)
        => await _context.CategoriasRefaccions
            .AsNoTracking()
            .OrderBy(c => c.NombreCategoria)
            .Select(c => new CategoriaRefaccionDto
            {
                IdCategoriaRefaccion = c.IdCategoriaRefaccion,
                NombreCategoria = c.NombreCategoria
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AlmacenDto>> GetAlmacenesAsync(CancellationToken cancellationToken = default)
        => await _context.Almacenes
            .AsNoTracking()
            .OrderBy(a => a.NombreAlmacen)
            .Select(a => new AlmacenDto
            {
                IdAlmacen = a.IdAlmacen,
                ClaveAlmacen = a.ClaveAlmacen,
                NombreAlmacen = a.NombreAlmacen,
                TipoAlmacen = a.TipoAlmacen,
                Activo = a.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UbicacionAlmacenDto>> GetUbicacionesAsync(int? idAlmacen, CancellationToken cancellationToken = default)
    {
        var query = _context.UbicacionesAlmacens.AsNoTracking().AsQueryable();
        if (idAlmacen.HasValue)
            query = query.Where(u => u.IdAlmacen == idAlmacen.Value);

        return await query
            .OrderBy(u => u.CodigoUbicacion)
            .Select(u => new UbicacionAlmacenDto
            {
                IdUbicacion = u.IdUbicacion,
                IdAlmacen = u.IdAlmacen,
                NombreAlmacen = u.IdAlmacenNavigation.NombreAlmacen,
                CodigoUbicacion = u.CodigoUbicacion
            })
            .ToListAsync(cancellationToken);
    }

    private static ValidationResult ValidateRefaccion(RefaccionSaveRequest r)
    {
        var res = ValidationResult.Ok();
        if (r.IdCategoriaRefaccion <= 0) res.AddError("IdCategoriaRefaccion es obligatorio.");
        if (r.IdUnidadMedida <= 0) res.AddError("IdUnidadMedida es obligatorio.");
        if (r.IdImpuesto <= 0) res.AddError("IdImpuesto es obligatorio.");
        if (string.IsNullOrWhiteSpace(r.Sku) || r.Sku.Trim().Length > 40) res.AddError("Sku es obligatorio (máx. 40).");
        if (string.IsNullOrWhiteSpace(r.NombreRefaccion) || r.NombreRefaccion.Trim().Length > 150) res.AddError("NombreRefaccion es obligatorio (máx. 150).");
        if (r.CostoPromedio < 0) res.AddError("CostoPromedio no puede ser negativo.");
        if (r.PrecioVenta < 0) res.AddError("PrecioVenta no puede ser negativo.");
        if (r.StockMinimo < 0 || r.StockMaximo < 0) res.AddError("StockMinimo y StockMaximo no pueden ser negativos.");
        return res;
    }
}
