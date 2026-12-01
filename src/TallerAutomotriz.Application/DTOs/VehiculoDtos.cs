namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Vehículo con columnas reales de <c>vehiculos</c>. Marca, modelo y tipo son calculados
/// porque en la tabla solo existe <c>id_modelo</c>.
/// </summary>
public sealed class VehiculoDto
{
    public int IdVehiculo { get; set; }
    public int IdModelo { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public short AnioModelo { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? NumeroMotor { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }

    /// <summary>Calculado desde modelos_vehiculo → marcas_vehiculo.</summary>
    public string Marca { get; set; } = string.Empty;

    /// <summary>Calculado desde modelos_vehiculo.nombre_modelo.</summary>
    public string Modelo { get; set; } = string.Empty;

    /// <summary>Calculado desde modelos_vehiculo → tipos_vehiculo.</summary>
    public string TipoVehiculo { get; set; } = string.Empty;
}

/// <summary>
/// Detalle de vehículo. El propietario actual NO está en <c>vehiculos</c>: se deriva de
/// <c>historial_propietarios</c> con <c>fecha_fin IS NULL</c>.
/// </summary>
public sealed class VehiculoDetalleDto
{
    public VehiculoDto Vehiculo { get; set; } = new();
    public PropietarioDto? PropietarioActual { get; set; }
    public KilometrajeDto? UltimoKilometraje { get; set; }
    public IReadOnlyList<DocumentoVehiculoDto> Documentos { get; set; } = Array.Empty<DocumentoVehiculoDto>();
}

public sealed class PropietarioDto
{
    public int IdHistorialPropietario { get; set; }
    public int IdVehiculo { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string MotivoCambio { get; set; } = string.Empty;
    public string? DocumentoAcreditacion { get; set; }
}

public sealed class KilometrajeDto
{
    public int IdHistorialKm { get; set; }
    public int IdVehiculo { get; set; }
    public int? IdRecepcion { get; set; }
    public int Kilometraje { get; set; }
    public DateTime FechaLectura { get; set; }
    public string Fuente { get; set; } = string.Empty;
}

public sealed class DocumentoVehiculoDto
{
    public int IdDocumentoVehiculo { get; set; }
    public int IdVehiculo { get; set; }
    public int IdUsuarioRegistro { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string? NumeroDocumento { get; set; }
    public DateOnly? FechaEmision { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public string ArchivoUrl { get; set; } = string.Empty;
}

public sealed class MarcaVehiculoDto
{
    public int IdMarca { get; set; }
    public string NombreMarca { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class TipoVehiculoDto
{
    public int IdTipoVehiculo { get; set; }
    public string NombreTipo { get; set; } = string.Empty;
}

public sealed class ModeloVehiculoDto
{
    public int IdModelo { get; set; }
    public int IdMarca { get; set; }
    public int IdTipoVehiculo { get; set; }
    public string NombreModelo { get; set; } = string.Empty;
    public short AnioInicio { get; set; }
    public short? AnioFin { get; set; }
    public string TipoCombustible { get; set; } = string.Empty;
    public string Transmision { get; set; } = string.Empty;
}

/// <summary>
/// Usuario de la tabla <c>usuarios</c> susceptible de registrar documentos.
/// La autenticación actual usa un administrador local, por lo que se necesita
/// seleccionar explícitamente un id de usuario válido de la base de datos.
/// </summary>
public sealed class UsuarioRegistroDto
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
}

public sealed class VehiculoSaveRequest
{
    public int IdModelo { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public short AnioModelo { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? NumeroMotor { get; set; }
}

public sealed class CambioPropietarioRequest
{
    public int IdCliente { get; set; }
    public DateOnly FechaInicio { get; set; }
    public string MotivoCambio { get; set; } = string.Empty;
    public string? DocumentoAcreditacion { get; set; }
}

public sealed class KilometrajeSaveRequest
{
    public int? IdRecepcion { get; set; }
    public int Kilometraje { get; set; }
    public DateTime FechaLectura { get; set; }
    public string Fuente { get; set; } = string.Empty;
}

public sealed class DocumentoVehiculoSaveRequest
{
    public int IdUsuarioRegistro { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string? NumeroDocumento { get; set; }
    public DateOnly? FechaEmision { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public string ArchivoUrl { get; set; } = string.Empty;
}
