using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Implementación del módulo de vehículos sobre el DbContext generado.
/// El dueño y el kilometraje se derivan de tablas históricas; no se inventan columnas.
/// </summary>
public sealed class VehiculoService : IVehiculoService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public VehiculoService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<VehiculoDto>> ListAsync(
        string? texto, bool? activo, int? idModelo,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Vehiculos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(v =>
                v.Vin.ToUpper().Contains(term) ||
                (v.Placas != null && v.Placas.ToUpper().Contains(term)) ||
                v.Color.Contains(term));
        }

        if (activo.HasValue)
            query = query.Where(v => v.Activo == activo.Value);

        if (idModelo.HasValue)
            query = query.Where(v => v.IdModelo == idModelo.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(v => v.Vin)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(v => new VehiculoDto
            {
                IdVehiculo = v.IdVehiculo,
                IdModelo = v.IdModelo,
                Vin = v.Vin,
                Placas = v.Placas,
                AnioModelo = v.AnioModelo,
                Color = v.Color,
                NumeroMotor = v.NumeroMotor,
                FechaRegistro = v.FechaRegistro,
                Activo = v.Activo,
                Marca = v.IdModeloNavigation.IdMarcaNavigation.NombreMarca,
                Modelo = v.IdModeloNavigation.NombreModelo,
                TipoVehiculo = v.IdModeloNavigation.IdTipoVehiculoNavigation.NombreTipo
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<VehiculoDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<VehiculoDetalleDto?> GetAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var vehiculo = await _context.Vehiculos
            .AsNoTracking()
            .Where(v => v.IdVehiculo == idVehiculo)
            .Select(v => new VehiculoDto
            {
                IdVehiculo = v.IdVehiculo,
                IdModelo = v.IdModelo,
                Vin = v.Vin,
                Placas = v.Placas,
                AnioModelo = v.AnioModelo,
                Color = v.Color,
                NumeroMotor = v.NumeroMotor,
                FechaRegistro = v.FechaRegistro,
                Activo = v.Activo,
                Marca = v.IdModeloNavigation.IdMarcaNavigation.NombreMarca,
                Modelo = v.IdModeloNavigation.NombreModelo,
                TipoVehiculo = v.IdModeloNavigation.IdTipoVehiculoNavigation.NombreTipo
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (vehiculo is null)
            return null;

        var propietario = await _context.HistorialPropietarios
            .AsNoTracking()
            .Where(h => h.IdVehiculo == idVehiculo && h.FechaFin == null)
            .OrderByDescending(h => h.FechaInicio)
            .Select(h => new PropietarioDto
            {
                IdHistorialPropietario = h.IdHistorialPropietario,
                IdVehiculo = h.IdVehiculo,
                IdCliente = h.IdCliente,
                NombreCliente = h.IdClienteNavigation.NombreRazonSocial,
                FechaInicio = h.FechaInicio,
                FechaFin = h.FechaFin,
                MotivoCambio = h.MotivoCambio,
                DocumentoAcreditacion = h.DocumentoAcreditacion
            })
            .FirstOrDefaultAsync(cancellationToken);

        var ultimoKm = await _context.HistorialKilometrajes
            .AsNoTracking()
            .Where(h => h.IdVehiculo == idVehiculo)
            .OrderByDescending(h => h.FechaLectura)
            .ThenByDescending(h => h.IdHistorialKm)
            .Select(h => new KilometrajeDto
            {
                IdHistorialKm = h.IdHistorialKm,
                IdVehiculo = h.IdVehiculo,
                IdRecepcion = h.IdRecepcion,
                Kilometraje = h.Kilometraje,
                FechaLectura = h.FechaLectura,
                Fuente = h.Fuente
            })
            .FirstOrDefaultAsync(cancellationToken);

        var documentos = await _context.DocumentosVehiculos
            .AsNoTracking()
            .Where(d => d.IdVehiculo == idVehiculo)
            .OrderBy(d => d.IdDocumentoVehiculo)
            .Select(d => new DocumentoVehiculoDto
            {
                IdDocumentoVehiculo = d.IdDocumentoVehiculo,
                IdVehiculo = d.IdVehiculo,
                IdUsuarioRegistro = d.IdUsuarioRegistro,
                TipoDocumento = d.TipoDocumento,
                NumeroDocumento = d.NumeroDocumento,
                FechaEmision = d.FechaEmision,
                FechaVencimiento = d.FechaVencimiento,
                ArchivoUrl = d.ArchivoUrl
            })
            .ToListAsync(cancellationToken);

        return new VehiculoDetalleDto
        {
            Vehiculo = vehiculo,
            PropietarioActual = propietario,
            UltimoKilometraje = ultimoKm,
            Documentos = documentos
        };
    }

    public async Task<ServiceResult<VehiculoDto>> CreateAsync(
        VehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = VehiculoValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<VehiculoDto>.Invalid(validation);

        if (!await _context.ModelosVehiculos.AnyAsync(m => m.IdModelo == request.IdModelo, cancellationToken))
            return ServiceResult<VehiculoDto>.Invalid("IdModelo no existe en el catálogo.");

        var vin = request.Vin.Trim().ToUpperInvariant();
        if (await _context.Vehiculos.AsNoTracking().AnyAsync(v => v.Vin == vin, cancellationToken))
            return ServiceResult<VehiculoDto>.Conflict("Ya existe un vehículo con ese VIN.");

        var placas = Normalize(request.Placas);
        if (placas is not null &&
            await _context.Vehiculos.AsNoTracking().AnyAsync(v => v.Placas == placas, cancellationToken))
            return ServiceResult<VehiculoDto>.Conflict("Ya existe un vehículo con esas placas.");

        var entity = new Vehiculo
        {
            IdModelo = request.IdModelo,
            Vin = vin,
            Placas = placas,
            AnioModelo = request.AnioModelo,
            Color = request.Color.Trim(),
            NumeroMotor = Normalize(request.NumeroMotor),
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        };

        _context.Vehiculos.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<VehiculoDto>.Ok(await ToDtoAsync(entity.IdVehiculo, cancellationToken));
    }

    public async Task<ServiceResult<VehiculoDto>> UpdateAsync(
        int idVehiculo, VehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = VehiculoValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<VehiculoDto>.Invalid(validation);

        var entity = await _context.Vehiculos.FindAsync(new object[] { idVehiculo }, cancellationToken);
        if (entity is null)
            return ServiceResult<VehiculoDto>.NotFound("Vehículo no encontrado.");

        if (!await _context.ModelosVehiculos.AnyAsync(m => m.IdModelo == request.IdModelo, cancellationToken))
            return ServiceResult<VehiculoDto>.Invalid("IdModelo no existe en el catálogo.");

        var vin = request.Vin.Trim().ToUpperInvariant();
        if (await _context.Vehiculos.AsNoTracking()
                .AnyAsync(v => v.Vin == vin && v.IdVehiculo != idVehiculo, cancellationToken))
            return ServiceResult<VehiculoDto>.Conflict("Ya existe otro vehículo con ese VIN.");

        var placas = Normalize(request.Placas);
        if (placas is not null &&
            await _context.Vehiculos.AsNoTracking()
                .AnyAsync(v => v.Placas == placas && v.IdVehiculo != idVehiculo, cancellationToken))
            return ServiceResult<VehiculoDto>.Conflict("Ya existe otro vehículo con esas placas.");

        entity.IdModelo = request.IdModelo;
        entity.Vin = vin;
        entity.Placas = placas;
        entity.AnioModelo = request.AnioModelo;
        entity.Color = request.Color.Trim();
        entity.NumeroMotor = Normalize(request.NumeroMotor);

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<VehiculoDto>.Ok(await ToDtoAsync(idVehiculo, cancellationToken));
    }

    public async Task<ServiceResult<bool>> SetActivoAsync(
        int idVehiculo, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Vehiculos.FindAsync(new object[] { idVehiculo }, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Vehículo no encontrado.");

        entity.Activo = activo;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<PropietarioDto>> CambiarPropietarioAsync(
        int idVehiculo, CambioPropietarioRequest request, CancellationToken cancellationToken = default)
    {
        var validation = VehiculoValidator.ValidateCambioPropietario(request);
        if (!validation.IsValid)
            return ServiceResult<PropietarioDto>.Invalid(validation);

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == idVehiculo, cancellationToken))
            return ServiceResult<PropietarioDto>.NotFound("Vehículo no encontrado.");

        var cliente = await _context.Clientes.AsNoTracking()
            .Where(c => c.IdCliente == request.IdCliente)
            .Select(c => new { c.IdCliente, c.NombreRazonSocial })
            .FirstOrDefaultAsync(cancellationToken);
        if (cliente is null)
            return ServiceResult<PropietarioDto>.Invalid("IdCliente no existe.");

        var vigente = await _context.HistorialPropietarios
            .FirstOrDefaultAsync(h => h.IdVehiculo == idVehiculo && h.FechaFin == null, cancellationToken);

        if (vigente is not null)
        {
            if (request.FechaInicio <= vigente.FechaInicio)
                return ServiceResult<PropietarioDto>.Invalid(
                    "FechaInicio debe ser posterior a la del propietario vigente.");

            vigente.FechaFin = request.FechaInicio.AddDays(-1);
        }

        var entidad = new HistorialPropietario
        {
            IdVehiculo = idVehiculo,
            IdCliente = request.IdCliente,
            FechaInicio = request.FechaInicio,
            FechaFin = null,
            MotivoCambio = request.MotivoCambio.Trim().ToLowerInvariant(),
            DocumentoAcreditacion = Normalize(request.DocumentoAcreditacion)
        };

        _context.HistorialPropietarios.Add(entidad);

        // Una sola llamada a SaveChanges: EF Core la envuelve en transacción implícita
        // cuando el proveedor es relacional, evitando dos propietarios vigentes.
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<PropietarioDto>.Ok(new PropietarioDto
        {
            IdHistorialPropietario = entidad.IdHistorialPropietario,
            IdVehiculo = entidad.IdVehiculo,
            IdCliente = entidad.IdCliente,
            NombreCliente = cliente.NombreRazonSocial,
            FechaInicio = entidad.FechaInicio,
            FechaFin = entidad.FechaFin,
            MotivoCambio = entidad.MotivoCambio,
            DocumentoAcreditacion = entidad.DocumentoAcreditacion
        });
    }

    public async Task<IReadOnlyList<PropietarioDto>> GetHistorialPropietariosAsync(
        int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.HistorialPropietarios
            .AsNoTracking()
            .Where(h => h.IdVehiculo == idVehiculo)
            .OrderByDescending(h => h.FechaInicio)
            .Select(h => new PropietarioDto
            {
                IdHistorialPropietario = h.IdHistorialPropietario,
                IdVehiculo = h.IdVehiculo,
                IdCliente = h.IdCliente,
                NombreCliente = h.IdClienteNavigation.NombreRazonSocial,
                FechaInicio = h.FechaInicio,
                FechaFin = h.FechaFin,
                MotivoCambio = h.MotivoCambio,
                DocumentoAcreditacion = h.DocumentoAcreditacion
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<KilometrajeDto>> RegistrarKilometrajeAsync(
        int idVehiculo, KilometrajeSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = VehiculoValidator.ValidateKilometraje(request);
        if (!validation.IsValid)
            return ServiceResult<KilometrajeDto>.Invalid(validation);

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == idVehiculo, cancellationToken))
            return ServiceResult<KilometrajeDto>.NotFound("Vehículo no encontrado.");

        if (request.IdRecepcion.HasValue &&
            !await _context.Recepciones.AnyAsync(r => r.IdRecepcion == request.IdRecepcion.Value, cancellationToken))
            return ServiceResult<KilometrajeDto>.Invalid("IdRecepcion no existe.");

        var entity = new HistorialKilometraje
        {
            IdVehiculo = idVehiculo,
            IdRecepcion = request.IdRecepcion,
            Kilometraje = request.Kilometraje,
            FechaLectura = request.FechaLectura,
            Fuente = request.Fuente.Trim().ToLowerInvariant()
        };

        _context.HistorialKilometrajes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<KilometrajeDto>.Ok(new KilometrajeDto
        {
            IdHistorialKm = entity.IdHistorialKm,
            IdVehiculo = entity.IdVehiculo,
            IdRecepcion = entity.IdRecepcion,
            Kilometraje = entity.Kilometraje,
            FechaLectura = entity.FechaLectura,
            Fuente = entity.Fuente
        });
    }

    public async Task<IReadOnlyList<KilometrajeDto>> GetHistorialKilometrajeAsync(
        int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.HistorialKilometrajes
            .AsNoTracking()
            .Where(h => h.IdVehiculo == idVehiculo)
            .OrderByDescending(h => h.FechaLectura)
            .ThenByDescending(h => h.IdHistorialKm)
            .Select(h => new KilometrajeDto
            {
                IdHistorialKm = h.IdHistorialKm,
                IdVehiculo = h.IdVehiculo,
                IdRecepcion = h.IdRecepcion,
                Kilometraje = h.Kilometraje,
                FechaLectura = h.FechaLectura,
                Fuente = h.Fuente
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<DocumentoVehiculoDto>> CreateDocumentoAsync(
        int idVehiculo, DocumentoVehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = VehiculoValidator.ValidateDocumento(request);
        if (!validation.IsValid)
            return ServiceResult<DocumentoVehiculoDto>.Invalid(validation);

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == idVehiculo, cancellationToken))
            return ServiceResult<DocumentoVehiculoDto>.NotFound("Vehículo no encontrado.");

        if (!await _context.Usuarios.AnyAsync(u => u.IdUsuario == request.IdUsuarioRegistro && u.Activo, cancellationToken))
            return ServiceResult<DocumentoVehiculoDto>.Invalid("IdUsuarioRegistro no corresponde a un usuario activo.");

        var entity = new DocumentosVehiculo
        {
            IdVehiculo = idVehiculo,
            IdUsuarioRegistro = request.IdUsuarioRegistro,
            TipoDocumento = request.TipoDocumento.Trim().ToLowerInvariant(),
            NumeroDocumento = Normalize(request.NumeroDocumento),
            FechaEmision = request.FechaEmision,
            FechaVencimiento = request.FechaVencimiento,
            ArchivoUrl = request.ArchivoUrl.Trim()
        };

        _context.DocumentosVehiculos.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<DocumentoVehiculoDto>.Ok(new DocumentoVehiculoDto
        {
            IdDocumentoVehiculo = entity.IdDocumentoVehiculo,
            IdVehiculo = entity.IdVehiculo,
            IdUsuarioRegistro = entity.IdUsuarioRegistro,
            TipoDocumento = entity.TipoDocumento,
            NumeroDocumento = entity.NumeroDocumento,
            FechaEmision = entity.FechaEmision,
            FechaVencimiento = entity.FechaVencimiento,
            ArchivoUrl = entity.ArchivoUrl
        });
    }

    public async Task<ServiceResult<bool>> DeleteDocumentoAsync(
        int idVehiculo, int idDocumento, CancellationToken cancellationToken = default)
    {
        var entity = await _context.DocumentosVehiculos
            .FirstOrDefaultAsync(d => d.IdDocumentoVehiculo == idDocumento && d.IdVehiculo == idVehiculo, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Documento no encontrado.");

        _context.DocumentosVehiculos.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<IReadOnlyList<MarcaVehiculoDto>> GetMarcasAsync(CancellationToken cancellationToken = default) =>
        await _context.MarcasVehiculos
            .AsNoTracking()
            .Where(m => m.Activo)
            .OrderBy(m => m.NombreMarca)
            .Select(m => new MarcaVehiculoDto
            {
                IdMarca = m.IdMarca,
                NombreMarca = m.NombreMarca,
                Activo = m.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TipoVehiculoDto>> GetTiposAsync(CancellationToken cancellationToken = default) =>
        await _context.TiposVehiculos
            .AsNoTracking()
            .OrderBy(t => t.NombreTipo)
            .Select(t => new TipoVehiculoDto
            {
                IdTipoVehiculo = t.IdTipoVehiculo,
                NombreTipo = t.NombreTipo
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ModeloVehiculoDto>> GetModelosAsync(
        int? idMarca, CancellationToken cancellationToken = default)
    {
        var query = _context.ModelosVehiculos.AsNoTracking();
        if (idMarca.HasValue)
            query = query.Where(m => m.IdMarca == idMarca.Value);

        return await query
            .OrderBy(m => m.NombreModelo)
            .ThenBy(m => m.AnioInicio)
            .Select(m => new ModeloVehiculoDto
            {
                IdModelo = m.IdModelo,
                IdMarca = m.IdMarca,
                IdTipoVehiculo = m.IdTipoVehiculo,
                NombreModelo = m.NombreModelo,
                AnioInicio = m.AnioInicio,
                AnioFin = m.AnioFin,
                TipoCombustible = m.TipoCombustible,
                Transmision = m.Transmision
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UsuarioRegistroDto>> GetUsuariosRegistroAsync(
        CancellationToken cancellationToken = default) =>
        await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Activo)
            .OrderBy(u => u.NombreUsuario)
            .Select(u => new UsuarioRegistroDto
            {
                IdUsuario = u.IdUsuario,
                NombreUsuario = u.NombreUsuario
            })
            .ToListAsync(cancellationToken);

    private async Task<VehiculoDto> ToDtoAsync(int idVehiculo, CancellationToken cancellationToken)
    {
        var dto = await _context.Vehiculos
            .AsNoTracking()
            .Where(v => v.IdVehiculo == idVehiculo)
            .Select(v => new VehiculoDto
            {
                IdVehiculo = v.IdVehiculo,
                IdModelo = v.IdModelo,
                Vin = v.Vin,
                Placas = v.Placas,
                AnioModelo = v.AnioModelo,
                Color = v.Color,
                NumeroMotor = v.NumeroMotor,
                FechaRegistro = v.FechaRegistro,
                Activo = v.Activo,
                Marca = v.IdModeloNavigation.IdMarcaNavigation.NombreMarca,
                Modelo = v.IdModeloNavigation.NombreModelo,
                TipoVehiculo = v.IdModeloNavigation.IdTipoVehiculoNavigation.NombreTipo
            })
            .FirstAsync(cancellationToken);
        return dto;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
}
