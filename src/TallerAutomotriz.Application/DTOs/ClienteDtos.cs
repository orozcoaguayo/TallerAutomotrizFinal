namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Cliente con las columnas reales de la tabla <c>clientes</c>.
/// Correo y teléfono se consultan en <see cref="ContactoClienteDto"/>.
/// </summary>
public sealed class ClienteDto
{
    public int IdCliente { get; set; }
    public string TipoPersona { get; set; } = string.Empty;
    public string NombreRazonSocial { get; set; } = string.Empty;
    public string? ApellidoPaterno { get; set; }
    public string? ApellidoMaterno { get; set; }
    public string? Rfc { get; set; }
    public string? RegimenFiscal { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public decimal LimiteCredito { get; set; }
    public bool AceptaAvisoPrivacidad { get; set; }
    public DateTime? FechaAceptacionAviso { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}

/// <summary>
/// Detalle de cliente con contactos, direcciones y saldo calculado.
/// El saldo NO es una columna: se deriva de facturas menos pagos aplicados.
/// </summary>
public sealed class ClienteDetalleDto
{
    public ClienteDto Cliente { get; set; } = new();
    public IReadOnlyList<ContactoClienteDto> Contactos { get; set; } = Array.Empty<ContactoClienteDto>();
    public IReadOnlyList<DireccionClienteDto> Direcciones { get; set; } = Array.Empty<DireccionClienteDto>();

    /// <summary>Calculado: SUM(facturas.total no canceladas) - SUM(detalle_pago.monto de pagos aplicados).</summary>
    public decimal SaldoCalculado { get; set; }
}

public sealed class ContactoClienteDto
{
    public int IdContactoCliente { get; set; }
    public int IdCliente { get; set; }
    public string TipoContacto { get; set; } = string.Empty;
    public string ValorContacto { get; set; } = string.Empty;
    public string? NombreContacto { get; set; }
    public bool EsPrincipal { get; set; }
    public bool AceptaNotificaciones { get; set; }
}

public sealed class DireccionClienteDto
{
    public int IdDireccionCliente { get; set; }
    public int IdCliente { get; set; }
    public string TipoDireccion { get; set; } = string.Empty;
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public bool EsPrincipal { get; set; }
}

/// <summary>
/// Datos editables del cliente. <c>FechaRegistro</c> y <c>Activo</c> los asigna el servicio.
/// </summary>
public sealed class ClienteSaveRequest
{
    public string TipoPersona { get; set; } = string.Empty;
    public string NombreRazonSocial { get; set; } = string.Empty;
    public string? ApellidoPaterno { get; set; }
    public string? ApellidoMaterno { get; set; }
    public string? Rfc { get; set; }
    public string? RegimenFiscal { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public decimal LimiteCredito { get; set; }
    public bool AceptaAvisoPrivacidad { get; set; }
    public DateTime? FechaAceptacionAviso { get; set; }
}

public sealed class ContactoClienteSaveRequest
{
    public string TipoContacto { get; set; } = string.Empty;
    public string ValorContacto { get; set; } = string.Empty;
    public string? NombreContacto { get; set; }
    public bool EsPrincipal { get; set; }
    public bool AceptaNotificaciones { get; set; }
}

public sealed class DireccionClienteSaveRequest
{
    public string TipoDireccion { get; set; } = string.Empty;
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public bool EsPrincipal { get; set; }
}

public sealed class ActivoRequest
{
    public bool Activo { get; set; }
}
