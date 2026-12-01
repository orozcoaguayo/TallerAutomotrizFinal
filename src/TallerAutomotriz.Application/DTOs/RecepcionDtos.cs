namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Recepción con columnas reales de <c>recepciones</c>. El folio se genera en la API
/// porque la BD no tiene tabla de series/folios.
/// </summary>
public sealed class RecepcionDto
{
    public int IdRecepcion { get; set; }
    public int? IdCita { get; set; }
    public int IdVehiculo { get; set; }
    public string Vin { get; set; } = string.Empty;
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdEmpleadoRecepciona { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string FolioRecepcion { get; set; } = string.Empty;
    public DateTime FechaHoraRecepcion { get; set; }
    public string NivelCombustible { get; set; } = string.Empty;
    public string MotivoIngreso { get; set; } = string.Empty;
    public string? ObjetosPersonales { get; set; }
    public string Estatus { get; set; } = string.Empty;

    /// <summary>Calculado: lectura insertada en historial_kilometraje con fuente 'recepcion'.</summary>
    public int? KilometrajeRegistrado { get; set; }
}

public sealed class RecepcionSaveRequest
{
    public int? IdCita { get; set; }
    public int IdVehiculo { get; set; }
    public int IdCliente { get; set; }
    public int IdEmpleadoRecepciona { get; set; }
    public string NivelCombustible { get; set; } = string.Empty;
    public string MotivoIngreso { get; set; } = string.Empty;
    public string? ObjetosPersonales { get; set; }
    public int? Kilometraje { get; set; }
    public DateTime? FechaKilometraje { get; set; }
}

public sealed class RecepcionUpdateRequest
{
    public int IdEmpleadoRecepciona { get; set; }
    public string NivelCombustible { get; set; } = string.Empty;
    public string MotivoIngreso { get; set; } = string.Empty;
    public string? ObjetosPersonales { get; set; }
}

public sealed class RecepcionCambioEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}
