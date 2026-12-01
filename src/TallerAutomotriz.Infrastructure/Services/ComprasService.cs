using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Módulos de Proveedores, Órdenes de Compra y Recepción de Mercancías con actualización atómica de existencias.
/// </summary>
public sealed class ComprasService : IComprasService
{
    private const int MaxPageSize = 100;
    private static readonly string[] TiposProveedor = { "refacciones", "herramienta", "consumibles", "servicios_externos" };
    private static readonly string[] EstatusProveedor = { "activo", "suspendido", "baja" };
    private static readonly string[] EstatusOc = { "borrador", "emitida", "parcial", "completa", "cancelada" };

    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public ComprasService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<PagedResult<ProveedorDto>> ListProveedoresAsync(
        string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Proveedores.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.RazonSocial.ToUpper().Contains(term) ||
                (p.NombreComercial != null && p.NombreComercial.ToUpper().Contains(term)) ||
                p.Rfc.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(p => p.Estatus == estatus.Trim().ToLowerInvariant());

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(p => p.RazonSocial)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(p => new ProveedorDto
            {
                IdProveedor = p.IdProveedor,
                RazonSocial = p.RazonSocial,
                NombreComercial = p.NombreComercial,
                Rfc = p.Rfc,
                TipoProveedor = p.TipoProveedor,
                DiasCredito = p.DiasCredito,
                LimiteCredito = p.LimiteCredito,
                Calificacion = p.Calificacion,
                DireccionFiscal = p.DireccionFiscal,
                Estatus = p.Estatus,
                FechaAlta = p.FechaAlta
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<ProveedorDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ProveedorDto?> GetProveedorAsync(int idProveedor, CancellationToken cancellationToken = default)
        => await _context.Proveedores
            .AsNoTracking()
            .Where(p => p.IdProveedor == idProveedor)
            .Select(p => new ProveedorDto
            {
                IdProveedor = p.IdProveedor,
                RazonSocial = p.RazonSocial,
                NombreComercial = p.NombreComercial,
                Rfc = p.Rfc,
                TipoProveedor = p.TipoProveedor,
                DiasCredito = p.DiasCredito,
                LimiteCredito = p.LimiteCredito,
                Calificacion = p.Calificacion,
                DireccionFiscal = p.DireccionFiscal,
                Estatus = p.Estatus,
                FechaAlta = p.FechaAlta,
                Contactos = p.ContactosProveedors.Select(c => new ContactoProveedorDto
                {
                    IdContactoProveedor = c.IdContactoProveedor,
                    IdProveedor = c.IdProveedor,
                    NombreContacto = c.NombreContacto,
                    Puesto = c.Puesto,
                    Telefono = c.Telefono,
                    Correo = c.Correo,
                    EsPrincipal = c.EsPrincipal
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<ProveedorDto>> CreateProveedorAsync(
        ProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateProveedor(request);
        if (!validation.IsValid)
            return ServiceResult<ProveedorDto>.Invalid(validation);

        var rfc = request.Rfc.Trim().ToUpperInvariant();
        if (await _context.Proveedores.AnyAsync(p => p.Rfc.ToUpper() == rfc, cancellationToken))
            return ServiceResult<ProveedorDto>.Conflict("Ya existe un proveedor con ese RFC.");

        var entity = new Proveedore
        {
            RazonSocial = request.RazonSocial.Trim(),
            NombreComercial = request.NombreComercial?.Trim(),
            Rfc = rfc,
            TipoProveedor = request.TipoProveedor.Trim().ToLowerInvariant(),
            DiasCredito = request.DiasCredito,
            LimiteCredito = request.LimiteCredito,
            Calificacion = request.Calificacion,
            DireccionFiscal = request.DireccionFiscal?.Trim(),
            Estatus = "activo",
            FechaAlta = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        _context.Proveedores.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("proveedores", entity.IdProveedor.ToString(), "INSERT", null,
            new { entity.RazonSocial, entity.Rfc, entity.TipoProveedor }, cancellationToken: cancellationToken);

        return ServiceResult<ProveedorDto>.Ok((await GetProveedorAsync(entity.IdProveedor, cancellationToken))!);
    }

    public async Task<ServiceResult<ProveedorDto>> UpdateProveedorAsync(
        int idProveedor, ProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateProveedor(request);
        if (!validation.IsValid)
            return ServiceResult<ProveedorDto>.Invalid(validation);

        var entity = await _context.Proveedores.FindAsync(new object[] { idProveedor }, cancellationToken);
        if (entity is null)
            return ServiceResult<ProveedorDto>.NotFound("Proveedor no encontrado.");

        var rfc = request.Rfc.Trim().ToUpperInvariant();
        if (await _context.Proveedores.AnyAsync(p => p.IdProveedor != idProveedor && p.Rfc.ToUpper() == rfc, cancellationToken))
            return ServiceResult<ProveedorDto>.Conflict("Otro proveedor ya tiene ese RFC.");

        entity.RazonSocial = request.RazonSocial.Trim();
        entity.NombreComercial = request.NombreComercial?.Trim();
        entity.Rfc = rfc;
        entity.TipoProveedor = request.TipoProveedor.Trim().ToLowerInvariant();
        entity.DiasCredito = request.DiasCredito;
        entity.LimiteCredito = request.LimiteCredito;
        entity.Calificacion = request.Calificacion;
        entity.DireccionFiscal = request.DireccionFiscal?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("proveedores", idProveedor.ToString(), "UPDATE", null,
            new { entity.RazonSocial, entity.Rfc }, cancellationToken: cancellationToken);

        return ServiceResult<ProveedorDto>.Ok((await GetProveedorAsync(idProveedor, cancellationToken))!);
    }

    public async Task<ServiceResult<bool>> ChangeProveedorEstatusAsync(
        int idProveedor, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusProveedor.Contains(nuevo))
            return ServiceResult<bool>.Invalid("Estatus debe ser 'activo', 'suspendido' o 'baja'.");

        var entity = await _context.Proveedores.FindAsync(new object[] { idProveedor }, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Proveedor no encontrado.");

        entity.Estatus = nuevo;
        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("proveedores", idProveedor.ToString(), "UPDATE", null, new { entity.Estatus }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<ContactoProveedorDto>> AddContactoProveedorAsync(
        int idProveedor, ContactoProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.NombreContacto) || request.NombreContacto.Trim().Length > 100)
            return ServiceResult<ContactoProveedorDto>.Invalid("NombreContacto es obligatorio (máx. 100).");

        if (!await _context.Proveedores.AnyAsync(p => p.IdProveedor == idProveedor, cancellationToken))
            return ServiceResult<ContactoProveedorDto>.NotFound("Proveedor no encontrado.");

        var entity = new ContactosProveedor
        {
            IdProveedor = idProveedor,
            NombreContacto = request.NombreContacto.Trim(),
            Puesto = request.Puesto?.Trim(),
            Telefono = request.Telefono?.Trim(),
            Correo = request.Correo?.Trim(),
            EsPrincipal = request.EsPrincipal
        };

        _context.ContactosProveedors.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<ContactoProveedorDto>.Ok(new ContactoProveedorDto
        {
            IdContactoProveedor = entity.IdContactoProveedor,
            IdProveedor = entity.IdProveedor,
            NombreContacto = entity.NombreContacto,
            Puesto = entity.Puesto,
            Telefono = entity.Telefono,
            Correo = entity.Correo,
            EsPrincipal = entity.EsPrincipal
        });
    }

    public async Task<ServiceResult<bool>> DeleteContactoProveedorAsync(
        int idProveedor, int idContacto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ContactosProveedors
            .FirstOrDefaultAsync(c => c.IdContactoProveedor == idContacto && c.IdProveedor == idProveedor, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Contacto de proveedor no encontrado.");

        _context.ContactosProveedors.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<PagedResult<OrdenCompraDto>> ListOrdenesCompraAsync(
        string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.OrdenesCompras.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(oc =>
                oc.FolioOc.ToUpper().Contains(term) ||
                oc.IdProveedorNavigation.RazonSocial.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(oc => oc.Estatus == estatus.Trim().ToLowerInvariant());

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(oc => oc.FechaEmision)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(oc => new OrdenCompraDto
            {
                IdOrdenCompra = oc.IdOrdenCompra,
                IdProveedor = oc.IdProveedor,
                RazonSocialProveedor = oc.IdProveedorNavigation.RazonSocial,
                IdEmpleadoCompra = oc.IdEmpleadoCompra,
                NombreEmpleado = (oc.IdEmpleadoCompraNavigation.Nombre + " " + oc.IdEmpleadoCompraNavigation.ApellidoPaterno).Trim(),
                IdAlmacenDestino = oc.IdAlmacenDestino,
                NombreAlmacen = oc.IdAlmacenDestinoNavigation.NombreAlmacen,
                FolioOc = oc.FolioOc,
                CondicionesPago = oc.CondicionesPago,
                Moneda = oc.Moneda,
                Estatus = oc.Estatus,
                FechaEmision = oc.FechaEmision,
                FechaEntregaEstimada = oc.FechaEntregaEstimada,
                TotalEstimado = oc.DetalleOrdenCompras.Sum(d =>
                    d.CantidadOrdenada * d.CostoUnitario * (1m - d.DescuentoPct / 100m))
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<OrdenCompraDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<OrdenCompraDto?> GetOrdenCompraAsync(int idOrdenCompra, CancellationToken cancellationToken = default)
        => await _context.OrdenesCompras
            .AsNoTracking()
            .Where(oc => oc.IdOrdenCompra == idOrdenCompra)
            .Select(oc => new OrdenCompraDto
            {
                IdOrdenCompra = oc.IdOrdenCompra,
                IdProveedor = oc.IdProveedor,
                RazonSocialProveedor = oc.IdProveedorNavigation.RazonSocial,
                IdEmpleadoCompra = oc.IdEmpleadoCompra,
                NombreEmpleado = (oc.IdEmpleadoCompraNavigation.Nombre + " " + oc.IdEmpleadoCompraNavigation.ApellidoPaterno).Trim(),
                IdAlmacenDestino = oc.IdAlmacenDestino,
                NombreAlmacen = oc.IdAlmacenDestinoNavigation.NombreAlmacen,
                FolioOc = oc.FolioOc,
                CondicionesPago = oc.CondicionesPago,
                Moneda = oc.Moneda,
                Estatus = oc.Estatus,
                FechaEmision = oc.FechaEmision,
                FechaEntregaEstimada = oc.FechaEntregaEstimada,
                TotalEstimado = oc.DetalleOrdenCompras.Sum(d =>
                    d.CantidadOrdenada * d.CostoUnitario * (1m - d.DescuentoPct / 100m)),
                Detalles = oc.DetalleOrdenCompras.Select(d => new DetalleOrdenCompraDto
                {
                    IdDetalleOrdenCompra = d.IdDetalleOrdenCompra,
                    IdRefaccion = d.IdRefaccion,
                    Sku = d.IdRefaccionNavigation.Sku,
                    NombreRefaccion = d.IdRefaccionNavigation.NombreRefaccion,
                    IdImpuesto = d.IdImpuesto,
                    CantidadOrdenada = d.CantidadOrdenada,
                    CantidadRecibidaAcumulada = d.DetalleRecepcionCompras.Sum(r => (decimal?)r.CantidadRecibida) ?? 0m,
                    CostoUnitario = d.CostoUnitario,
                    DescuentoPct = d.DescuentoPct
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<OrdenCompraDto>> CreateOrdenCompraAsync(
        OrdenCompraCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.IdProveedor <= 0 || request.IdEmpleadoCompra <= 0 || request.IdAlmacenDestino <= 0)
            return ServiceResult<OrdenCompraDto>.Invalid("Proveedor, empleado comprador y almacén destino son obligatorios.");
        if (request.Detalles is null || request.Detalles.Count == 0)
            return ServiceResult<OrdenCompraDto>.Invalid("Debe incluir al menos una refacción en la orden de compra.");

        if (!await _context.Proveedores.AnyAsync(p => p.IdProveedor == request.IdProveedor && p.Estatus == "activo", cancellationToken))
            return ServiceResult<OrdenCompraDto>.Invalid("Proveedor no encontrado o no está activo.");
        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoCompra && e.Estatus == "activo", cancellationToken))
            return ServiceResult<OrdenCompraDto>.Invalid("Empleado comprador no encontrado o inactivo.");
        if (!await _context.Almacenes.AnyAsync(a => a.IdAlmacen == request.IdAlmacenDestino && a.Activo, cancellationToken))
            return ServiceResult<OrdenCompraDto>.Invalid("Almacén destino no encontrado o inactivo.");

        var refaccionIds = request.Detalles.Select(d => d.IdRefaccion).ToList();
        if (refaccionIds.Count != refaccionIds.Distinct().Count())
            return ServiceResult<OrdenCompraDto>.Invalid("No puede repetir la misma refacción en la misma orden de compra.");

        foreach (var d in request.Detalles)
        {
            if (d.CantidadOrdenada <= 0 || d.CostoUnitario < 0 || d.DescuentoPct < 0 || d.DescuentoPct > 100)
                return ServiceResult<OrdenCompraDto>.Invalid("CantidadOrdenada > 0, CostoUnitario >= 0 y DescuentoPct entre 0 y 100.");
            if (!await _context.Refacciones.AnyAsync(r => r.IdRefaccion == d.IdRefaccion, cancellationToken))
                return ServiceResult<OrdenCompraDto>.NotFound($"Refacción {d.IdRefaccion} no encontrada.");
            if (!await _context.Impuestos.AnyAsync(i => i.IdImpuesto == d.IdImpuesto, cancellationToken))
                return ServiceResult<OrdenCompraDto>.NotFound($"Impuesto {d.IdImpuesto} no encontrado.");
        }

        var folio = await FolioHelper.GenerarUnicoAsync(
            "OC",
            (v, ct) => _context.OrdenesCompras.AnyAsync(x => x.FolioOc == v, ct),
            cancellationToken);

        var oc = new OrdenesCompra
        {
            IdProveedor = request.IdProveedor,
            IdEmpleadoCompra = request.IdEmpleadoCompra,
            IdAlmacenDestino = request.IdAlmacenDestino,
            FolioOc = folio,
            CondicionesPago = string.IsNullOrWhiteSpace(request.CondicionesPago) ? "Contado" : request.CondicionesPago.Trim(),
            Moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant()[..Math.Min(3, request.Moneda.Trim().Length)],
            Estatus = "emitida",
            FechaEmision = DateTime.UtcNow,
            FechaEntregaEstimada = request.FechaEntregaEstimada
        };

        foreach (var d in request.Detalles)
        {
            oc.DetalleOrdenCompras.Add(new DetalleOrdenCompra
            {
                IdRefaccion = d.IdRefaccion,
                IdImpuesto = d.IdImpuesto,
                CantidadOrdenada = d.CantidadOrdenada,
                CostoUnitario = d.CostoUnitario,
                DescuentoPct = d.DescuentoPct
            });
        }

        _context.OrdenesCompras.Add(oc);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("ordenes_compra", oc.IdOrdenCompra.ToString(), "INSERT", null,
            new { oc.FolioOc, oc.IdProveedor, Lineas = oc.DetalleOrdenCompras.Count }, cancellationToken: cancellationToken);

        return ServiceResult<OrdenCompraDto>.Ok((await GetOrdenCompraAsync(oc.IdOrdenCompra, cancellationToken))!);
    }

    public async Task<ServiceResult<OrdenCompraDto>> ChangeOrdenCompraEstatusAsync(
        int idOrdenCompra, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusOc.Contains(nuevo))
            return ServiceResult<OrdenCompraDto>.Invalid("Estatus debe ser 'borrador', 'emitida', 'parcial', 'completa' o 'cancelada'.");

        var oc = await _context.OrdenesCompras.FindAsync(new object[] { idOrdenCompra }, cancellationToken);
        if (oc is null)
            return ServiceResult<OrdenCompraDto>.NotFound("Orden de compra no encontrada.");

        if (oc.Estatus is "completa" or "cancelada")
            return ServiceResult<OrdenCompraDto>.Conflict("No se puede cambiar el estatus de una orden completa o cancelada.");

        oc.Estatus = nuevo;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("ordenes_compra", idOrdenCompra.ToString(), "UPDATE", null, new { oc.Estatus }, cancellationToken: cancellationToken);
        return ServiceResult<OrdenCompraDto>.Ok((await GetOrdenCompraAsync(idOrdenCompra, cancellationToken))!);
    }

    public async Task<PagedResult<RecepcionCompraDto>> ListRecepcionesCompraAsync(
        int? idOrdenCompra, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.RecepcionesCompras.AsNoTracking().AsQueryable();
        if (idOrdenCompra.HasValue)
            query = query.Where(r => r.IdOrdenCompra == idOrdenCompra.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(r => r.FechaRecepcion)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(r => new RecepcionCompraDto
            {
                IdRecepcionCompra = r.IdRecepcionCompra,
                IdOrdenCompra = r.IdOrdenCompra,
                FolioOc = r.IdOrdenCompraNavigation.FolioOc,
                RazonSocialProveedor = r.IdOrdenCompraNavigation.IdProveedorNavigation.RazonSocial,
                IdEmpleadoRecibe = r.IdEmpleadoRecibe,
                NombreEmpleado = (r.IdEmpleadoRecibeNavigation.Nombre + " " + r.IdEmpleadoRecibeNavigation.ApellidoPaterno).Trim(),
                FolioRemision = r.FolioRemision,
                Estatus = r.Estatus,
                Observaciones = r.Observaciones,
                FechaRecepcion = r.FechaRecepcion,
                Detalles = r.DetalleRecepcionCompras.Select(d => new DetalleRecepcionCompraDto
                {
                    IdDetalleRecepcion = d.IdDetalleRecepcion,
                    IdDetalleOrdenCompra = d.IdDetalleOrdenCompra,
                    IdRefaccion = d.IdDetalleOrdenCompraNavigation.IdRefaccion,
                    NombreRefaccion = d.IdDetalleOrdenCompraNavigation.IdRefaccionNavigation.NombreRefaccion,
                    IdUbicacion = d.IdUbicacion,
                    CodigoUbicacion = d.IdUbicacionNavigation.CodigoUbicacion,
                    CantidadRecibida = d.CantidadRecibida,
                    CantidadRechazada = d.CantidadRechazada,
                    Lote = d.Lote,
                    FechaCaducidad = d.FechaCaducidad
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<RecepcionCompraDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<RecepcionCompraDto>> CreateRecepcionCompraAsync(
        RecepcionCompraCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.IdOrdenCompra <= 0 || request.IdEmpleadoRecibe <= 0)
            return ServiceResult<RecepcionCompraDto>.Invalid("IdOrdenCompra e IdEmpleadoRecibe son obligatorios.");
        if (string.IsNullOrWhiteSpace(request.FolioRemision) || request.FolioRemision.Trim().Length > 30)
            return ServiceResult<RecepcionCompraDto>.Invalid("FolioRemision es obligatorio (máx. 30).");
        if (request.Detalles is null || request.Detalles.Count == 0)
            return ServiceResult<RecepcionCompraDto>.Invalid("Debe indicar al menos una línea recibida.");

        var oc = await _context.OrdenesCompras
            .Include(o => o.DetalleOrdenCompras)
                .ThenInclude(d => d.DetalleRecepcionCompras)
            .FirstOrDefaultAsync(o => o.IdOrdenCompra == request.IdOrdenCompra, cancellationToken);

        if (oc is null)
            return ServiceResult<RecepcionCompraDto>.NotFound("Orden de compra no encontrada.");
        if (oc.Estatus is "cancelada" or "completa")
            return ServiceResult<RecepcionCompraDto>.Conflict("La orden de compra ya está completa o cancelada.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoRecibe && e.Estatus == "activo", cancellationToken))
            return ServiceResult<RecepcionCompraDto>.Invalid("Empleado que recibe no encontrado o inactivo.");

        var ahora = DateTime.UtcNow;
        var tieneDiferencias = false;

        var recepcion = new RecepcionesCompra
        {
            IdOrdenCompra = oc.IdOrdenCompra,
            IdEmpleadoRecibe = request.IdEmpleadoRecibe,
            FolioRemision = request.FolioRemision.Trim(),
            Observaciones = request.Observaciones?.Trim(),
            FechaRecepcion = ahora,
            Estatus = "completa"
        };

        var movimiento = new MovimientosInventario
        {
            IdAlmacenDestino = oc.IdAlmacenDestino,
            IdRecepcionCompraNavigation = recepcion,
            IdEmpleadoResponsable = request.IdEmpleadoRecibe,
            TipoMovimiento = "entrada_compra",
            FechaMovimiento = ahora,
            Observaciones = $"Entrada por recepción de compra {oc.FolioOc} / remisión {recepcion.FolioRemision}."
        };

        var acumuladosNuevos = new Dictionary<int, decimal>();

        foreach (var item in request.Detalles)
        {
            if (item.CantidadRecibida < 0 || item.CantidadRechazada < 0 || (item.CantidadRecibida == 0 && item.CantidadRechazada == 0))
                return ServiceResult<RecepcionCompraDto>.Invalid("Las cantidades recibida/rechazada deben ser >= 0 y al menos una > 0.");

            var doc = oc.DetalleOrdenCompras.FirstOrDefault(d => d.IdDetalleOrdenCompra == item.IdDetalleOrdenCompra);
            if (doc is null)
                return ServiceResult<RecepcionCompraDto>.NotFound($"Detalle de orden de compra {item.IdDetalleOrdenCompra} no pertenece a la orden.");

            if (!await _context.UbicacionesAlmacens.AnyAsync(u => u.IdUbicacion == item.IdUbicacion, cancellationToken))
                return ServiceResult<RecepcionCompraDto>.NotFound($"Ubicación {item.IdUbicacion} no encontrada.");

            if (item.CantidadRechazada > 0)
                tieneDiferencias = true;

            recepcion.DetalleRecepcionCompras.Add(new DetalleRecepcionCompra
            {
                IdDetalleOrdenCompra = doc.IdDetalleOrdenCompra,
                IdUbicacion = item.IdUbicacion,
                CantidadRecibida = item.CantidadRecibida,
                CantidadRechazada = item.CantidadRechazada,
                Lote = item.Lote?.Trim(),
                FechaCaducidad = item.FechaCaducidad
            });

            acumuladosNuevos[doc.IdDetalleOrdenCompra] =
                acumuladosNuevos.GetValueOrDefault(doc.IdDetalleOrdenCompra) + item.CantidadRecibida;

            if (item.CantidadRecibida > 0)
            {
                movimiento.DetalleMovimientos.Add(new DetalleMovimiento
                {
                    IdRefaccion = doc.IdRefaccion,
                    IdUbicacionDestino = item.IdUbicacion,
                    Cantidad = item.CantidadRecibida,
                    CostoUnitario = doc.CostoUnitario,
                    Lote = item.Lote?.Trim()
                });

                // Actualiza existencias de forma atómica en el mismo SaveChangesAsync
                var existencia = await _context.Existencias
                    .FirstOrDefaultAsync(e => e.IdRefaccion == doc.IdRefaccion && e.IdUbicacion == item.IdUbicacion, cancellationToken);

                if (existencia is null)
                {
                    _context.Existencias.Add(new Existencia
                    {
                        IdRefaccion = doc.IdRefaccion,
                        IdUbicacion = item.IdUbicacion,
                        CantidadDisponible = item.CantidadRecibida,
                        CantidadReservada = 0m,
                        FechaUltimoMovimiento = ahora
                    });
                }
                else
                {
                    existencia.CantidadDisponible += item.CantidadRecibida;
                    existencia.FechaUltimoMovimiento = ahora;
                }

                // Actualiza costo promedio ponderado simple si costo > 0
                var refaccion = await _context.Refacciones.FindAsync(new object[] { doc.IdRefaccion }, cancellationToken);
                if (refaccion is not null && doc.CostoUnitario > 0)
                {
                    refaccion.CostoPromedio = refaccion.CostoPromedio == 0
                        ? doc.CostoUnitario
                        : Math.Round((refaccion.CostoPromedio + doc.CostoUnitario) / 2m, 2);
                }
            }
        }

        // Verifica si todas las líneas de la OC quedaron completas
        var todaCompleta = true;
        foreach (var doc in oc.DetalleOrdenCompras)
        {
            var previa = doc.DetalleRecepcionCompras.Sum(r => r.CantidadRecibida);
            var actual = acumuladosNuevos.GetValueOrDefault(doc.IdDetalleOrdenCompra);
            if (previa + actual < doc.CantidadOrdenada)
                todaCompleta = false;
        }

        recepcion.Estatus = tieneDiferencias ? "con_diferencias" : (todaCompleta ? "completa" : "parcial");
        oc.Estatus = todaCompleta ? "completa" : "parcial";

        _context.RecepcionesCompras.Add(recepcion);
        if (movimiento.DetalleMovimientos.Count > 0)
            _context.MovimientosInventarios.Add(movimiento);

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("recepciones_compra", recepcion.IdRecepcionCompra.ToString(), "INSERT", null,
            new { oc.FolioOc, recepcion.FolioRemision, recepcion.Estatus, OcEstatus = oc.Estatus }, cancellationToken: cancellationToken);

        var lista = await ListRecepcionesCompraAsync(oc.IdOrdenCompra, 1, 5, cancellationToken);
        var dto = lista.Items.First(r => r.IdRecepcionCompra == recepcion.IdRecepcionCompra);
        return ServiceResult<RecepcionCompraDto>.Ok(dto);
    }

    private static ValidationResult ValidateProveedor(ProveedorSaveRequest r)
    {
        var res = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(r.RazonSocial) || r.RazonSocial.Trim().Length > 150)
            res.AddError("RazonSocial es obligatoria (máx. 150).");
        if (string.IsNullOrWhiteSpace(r.Rfc) || r.Rfc.Trim().Length is < 12 or > 13)
            res.AddError("Rfc debe tener 12 o 13 caracteres.");
        if (!TiposProveedor.Contains(r.TipoProveedor?.Trim().ToLowerInvariant() ?? string.Empty))
            res.AddError("TipoProveedor debe ser 'refacciones', 'herramienta', 'consumibles' o 'servicios_externos'.");
        if (r.DiasCredito < 0) res.AddError("DiasCredito no puede ser negativo.");
        if (r.LimiteCredito < 0) res.AddError("LimiteCredito no puede ser negativo.");
        if (r.Calificacion is < 0 or > 5) res.AddError("Calificacion debe estar entre 0 y 5.");
        return res;
    }
}
