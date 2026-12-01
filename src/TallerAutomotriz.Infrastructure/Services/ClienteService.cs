using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Implementación del módulo de clientes sobre el DbContext generado.
/// No crea ni modifica esquema: solo consulta y escribe columnas existentes.
/// </summary>
public sealed class ClienteService : IClienteService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public ClienteService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<ClienteDto>> ListAsync(
        string? texto, bool? activo, string? tipoPersona,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim();
            query = query.Where(c =>
                c.NombreRazonSocial.Contains(term) ||
                (c.Rfc != null && c.Rfc.Contains(term)) ||
                (c.ApellidoPaterno != null && c.ApellidoPaterno.Contains(term)) ||
                (c.ApellidoMaterno != null && c.ApellidoMaterno.Contains(term)));
        }

        if (activo.HasValue)
            query = query.Where(c => c.Activo == activo.Value);

        if (!string.IsNullOrWhiteSpace(tipoPersona))
        {
            var tipo = tipoPersona.Trim().ToLowerInvariant();
            query = query.Where(c => c.TipoPersona == tipo);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.NombreRazonSocial)
            .ThenBy(c => c.IdCliente)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new ClienteDto
            {
                IdCliente = c.IdCliente,
                TipoPersona = c.TipoPersona,
                NombreRazonSocial = c.NombreRazonSocial,
                ApellidoPaterno = c.ApellidoPaterno,
                ApellidoMaterno = c.ApellidoMaterno,
                Rfc = c.Rfc,
                RegimenFiscal = c.RegimenFiscal,
                FechaNacimiento = c.FechaNacimiento,
                LimiteCredito = c.LimiteCredito,
                AceptaAvisoPrivacidad = c.AceptaAvisoPrivacidad,
                FechaAceptacionAviso = c.FechaAceptacionAviso,
                FechaRegistro = c.FechaRegistro,
                Activo = c.Activo
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<ClienteDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<ClienteDetalleDto?> GetAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .Include(c => c.ContactosClientes)
            .Include(c => c.DireccionesClientes)
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente, cancellationToken);

        if (cliente is null)
            return null;

        // Saldo calculado: no existe columna en clientes. Se deriva de facturas y pagos aplicados.
        var facturado = await _context.Facturas
            .AsNoTracking()
            .Where(f => f.IdCliente == idCliente && f.Estatus != "cancelada")
            .SumAsync(f => f.Total, cancellationToken);

        var pagado = await (from detalle in _context.DetallePagos.AsNoTracking()
                            join pago in _context.Pagos.AsNoTracking() on detalle.IdPago equals pago.IdPago
                            where pago.IdCliente == idCliente && pago.Estatus == "aplicado"
                            select detalle.Monto)
            .SumAsync(cancellationToken);

        return new ClienteDetalleDto
        {
            Cliente = ToDto(cliente),
            Contactos = cliente.ContactosClientes.Select(ToDto).ToList(),
            Direcciones = cliente.DireccionesClientes.Select(ToDto).ToList(),
            SaldoCalculado = facturado - pagado
        };
    }

    public async Task<ServiceResult<ClienteDto>> CreateAsync(
        ClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<ClienteDto>.Invalid(validation);

        var rfc = Normalize(request.Rfc);
        if (rfc is not null &&
            await _context.Clientes.AsNoTracking().AnyAsync(c => c.Rfc == rfc, cancellationToken))
            return ServiceResult<ClienteDto>.Conflict("Ya existe un cliente con ese RFC.");

        var entity = new Cliente
        {
            TipoPersona = request.TipoPersona.Trim().ToLowerInvariant(),
            NombreRazonSocial = request.NombreRazonSocial.Trim(),
            ApellidoPaterno = Trim(request.ApellidoPaterno),
            ApellidoMaterno = Trim(request.ApellidoMaterno),
            Rfc = rfc,
            RegimenFiscal = Trim(request.RegimenFiscal),
            FechaNacimiento = request.FechaNacimiento,
            LimiteCredito = request.LimiteCredito,
            AceptaAvisoPrivacidad = request.AceptaAvisoPrivacidad,
            FechaAceptacionAviso = request.FechaAceptacionAviso,
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        };

        _context.Clientes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<ClienteDto>.Ok(ToDto(entity));
    }

    public async Task<ServiceResult<ClienteDto>> UpdateAsync(
        int idCliente, ClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<ClienteDto>.Invalid(validation);

        var entity = await _context.Clientes.FindAsync(new object[] { idCliente }, cancellationToken);
        if (entity is null)
            return ServiceResult<ClienteDto>.NotFound("Cliente no encontrado.");

        var rfc = Normalize(request.Rfc);
        if (rfc is not null &&
            await _context.Clientes.AsNoTracking().AnyAsync(c => c.Rfc == rfc && c.IdCliente != idCliente, cancellationToken))
            return ServiceResult<ClienteDto>.Conflict("Ya existe otro cliente con ese RFC.");

        entity.TipoPersona = request.TipoPersona.Trim().ToLowerInvariant();
        entity.NombreRazonSocial = request.NombreRazonSocial.Trim();
        entity.ApellidoPaterno = Trim(request.ApellidoPaterno);
        entity.ApellidoMaterno = Trim(request.ApellidoMaterno);
        entity.Rfc = rfc;
        entity.RegimenFiscal = Trim(request.RegimenFiscal);
        entity.FechaNacimiento = request.FechaNacimiento;
        entity.LimiteCredito = request.LimiteCredito;
        entity.AceptaAvisoPrivacidad = request.AceptaAvisoPrivacidad;
        entity.FechaAceptacionAviso = request.FechaAceptacionAviso;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<ClienteDto>.Ok(ToDto(entity));
    }

    public async Task<ServiceResult<bool>> SetActivoAsync(
        int idCliente, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Clientes.FindAsync(new object[] { idCliente }, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Cliente no encontrado.");

        entity.Activo = activo;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<ContactoClienteDto>> CreateContactoAsync(
        int idCliente, ContactoClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateContacto(request);
        if (!validation.IsValid)
            return ServiceResult<ContactoClienteDto>.Invalid(validation);

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == idCliente, cancellationToken))
            return ServiceResult<ContactoClienteDto>.NotFound("Cliente no encontrado.");

        var valor = request.ValorContacto.Trim();
        if (await _context.ContactosClientes.AsNoTracking()
                .AnyAsync(c => c.IdCliente == idCliente && c.ValorContacto == valor, cancellationToken))
            return ServiceResult<ContactoClienteDto>.Conflict("El contacto ya está registrado para este cliente.");

        if (request.EsPrincipal)
            await ClearPrincipalContactosAsync(idCliente, null, cancellationToken);

        var entity = new ContactosCliente
        {
            IdCliente = idCliente,
            TipoContacto = request.TipoContacto.Trim().ToLowerInvariant(),
            ValorContacto = valor,
            NombreContacto = Trim(request.NombreContacto),
            EsPrincipal = request.EsPrincipal,
            AceptaNotificaciones = request.AceptaNotificaciones
        };

        _context.ContactosClientes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<ContactoClienteDto>.Ok(ToDto(entity));
    }

    public async Task<ServiceResult<bool>> UpdateContactoAsync(
        int idCliente, int idContacto, ContactoClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateContacto(request);
        if (!validation.IsValid)
            return ServiceResult<bool>.Invalid(validation);

        var entity = await _context.ContactosClientes
            .FirstOrDefaultAsync(c => c.IdContactoCliente == idContacto && c.IdCliente == idCliente, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Contacto no encontrado.");

        var valor = request.ValorContacto.Trim();
        if (await _context.ContactosClientes.AsNoTracking()
                .AnyAsync(c => c.IdCliente == idCliente && c.ValorContacto == valor && c.IdContactoCliente != idContacto,
                    cancellationToken))
            return ServiceResult<bool>.Conflict("El contacto ya está registrado para este cliente.");

        if (request.EsPrincipal)
            await ClearPrincipalContactosAsync(idCliente, idContacto, cancellationToken);

        entity.TipoContacto = request.TipoContacto.Trim().ToLowerInvariant();
        entity.ValorContacto = valor;
        entity.NombreContacto = Trim(request.NombreContacto);
        entity.EsPrincipal = request.EsPrincipal;
        entity.AceptaNotificaciones = request.AceptaNotificaciones;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> DeleteContactoAsync(
        int idCliente, int idContacto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ContactosClientes
            .FirstOrDefaultAsync(c => c.IdContactoCliente == idContacto && c.IdCliente == idCliente, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Contacto no encontrado.");

        _context.ContactosClientes.Remove(entity);
        return await TryDeleteAsync(cancellationToken, "El contacto tiene registros dependientes y no se puede eliminar.");
    }

    public async Task<ServiceResult<DireccionClienteDto>> CreateDireccionAsync(
        int idCliente, DireccionClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateDireccion(request);
        if (!validation.IsValid)
            return ServiceResult<DireccionClienteDto>.Invalid(validation);

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == idCliente, cancellationToken))
            return ServiceResult<DireccionClienteDto>.NotFound("Cliente no encontrado.");

        if (request.EsPrincipal)
            await ClearPrincipalDireccionesAsync(idCliente, null, cancellationToken);

        var entity = new DireccionesCliente
        {
            IdCliente = idCliente,
            TipoDireccion = request.TipoDireccion.Trim().ToLowerInvariant(),
            Calle = request.Calle.Trim(),
            NumeroExterior = request.NumeroExterior.Trim(),
            NumeroInterior = Trim(request.NumeroInterior),
            Colonia = request.Colonia.Trim(),
            CodigoPostal = request.CodigoPostal.Trim(),
            Municipio = request.Municipio.Trim(),
            Estado = request.Estado.Trim(),
            EsPrincipal = request.EsPrincipal
        };

        _context.DireccionesClientes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<DireccionClienteDto>.Ok(ToDto(entity));
    }

    public async Task<ServiceResult<bool>> UpdateDireccionAsync(
        int idCliente, int idDireccion, DireccionClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ClienteValidator.ValidateDireccion(request);
        if (!validation.IsValid)
            return ServiceResult<bool>.Invalid(validation);

        var entity = await _context.DireccionesClientes
            .FirstOrDefaultAsync(d => d.IdDireccionCliente == idDireccion && d.IdCliente == idCliente, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Dirección no encontrada.");

        if (request.EsPrincipal)
            await ClearPrincipalDireccionesAsync(idCliente, idDireccion, cancellationToken);

        entity.TipoDireccion = request.TipoDireccion.Trim().ToLowerInvariant();
        entity.Calle = request.Calle.Trim();
        entity.NumeroExterior = request.NumeroExterior.Trim();
        entity.NumeroInterior = Trim(request.NumeroInterior);
        entity.Colonia = request.Colonia.Trim();
        entity.CodigoPostal = request.CodigoPostal.Trim();
        entity.Municipio = request.Municipio.Trim();
        entity.Estado = request.Estado.Trim();
        entity.EsPrincipal = request.EsPrincipal;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> DeleteDireccionAsync(
        int idCliente, int idDireccion, CancellationToken cancellationToken = default)
    {
        var entity = await _context.DireccionesClientes
            .FirstOrDefaultAsync(d => d.IdDireccionCliente == idDireccion && d.IdCliente == idCliente, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.NotFound("Dirección no encontrada.");

        _context.DireccionesClientes.Remove(entity);
        return await TryDeleteAsync(cancellationToken, "La dirección tiene registros dependientes y no se puede eliminar.");
    }

    private async Task ClearPrincipalContactosAsync(
        int idCliente, int? exceptId, CancellationToken cancellationToken)
    {
        var otros = await _context.ContactosClientes
            .Where(c => c.IdCliente == idCliente && c.EsPrincipal && c.IdContactoCliente != exceptId)
            .ToListAsync(cancellationToken);
        foreach (var contacto in otros)
            contacto.EsPrincipal = false;
    }

    private async Task ClearPrincipalDireccionesAsync(
        int idCliente, int? exceptId, CancellationToken cancellationToken)
    {
        var otras = await _context.DireccionesClientes
            .Where(d => d.IdCliente == idCliente && d.EsPrincipal && d.IdDireccionCliente != exceptId)
            .ToListAsync(cancellationToken);
        foreach (var direccion in otras)
            direccion.EsPrincipal = false;
    }

    private async Task<ServiceResult<bool>> TryDeleteAsync(
        CancellationToken cancellationToken, string conflictMessage)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceResult<bool>.Ok(true);
        }
        catch (DbUpdateException)
        {
            return ServiceResult<bool>.Conflict(conflictMessage);
        }
    }

    private static ClienteDto ToDto(Cliente e) => new()
    {
        IdCliente = e.IdCliente,
        TipoPersona = e.TipoPersona,
        NombreRazonSocial = e.NombreRazonSocial,
        ApellidoPaterno = e.ApellidoPaterno,
        ApellidoMaterno = e.ApellidoMaterno,
        Rfc = e.Rfc,
        RegimenFiscal = e.RegimenFiscal,
        FechaNacimiento = e.FechaNacimiento,
        LimiteCredito = e.LimiteCredito,
        AceptaAvisoPrivacidad = e.AceptaAvisoPrivacidad,
        FechaAceptacionAviso = e.FechaAceptacionAviso,
        FechaRegistro = e.FechaRegistro,
        Activo = e.Activo
    };

    private static ContactoClienteDto ToDto(ContactosCliente e) => new()
    {
        IdContactoCliente = e.IdContactoCliente,
        IdCliente = e.IdCliente,
        TipoContacto = e.TipoContacto,
        ValorContacto = e.ValorContacto,
        NombreContacto = e.NombreContacto,
        EsPrincipal = e.EsPrincipal,
        AceptaNotificaciones = e.AceptaNotificaciones
    };

    private static DireccionClienteDto ToDto(DireccionesCliente e) => new()
    {
        IdDireccionCliente = e.IdDireccionCliente,
        IdCliente = e.IdCliente,
        TipoDireccion = e.TipoDireccion,
        Calle = e.Calle,
        NumeroExterior = e.NumeroExterior,
        NumeroInterior = e.NumeroInterior,
        Colonia = e.Colonia,
        CodigoPostal = e.CodigoPostal,
        Municipio = e.Municipio,
        Estado = e.Estado,
        EsPrincipal = e.EsPrincipal
    };

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
