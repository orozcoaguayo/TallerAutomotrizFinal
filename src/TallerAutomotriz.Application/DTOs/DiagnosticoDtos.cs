namespace TallerAutomotriz.Application.DTOs;

/// <summary>Diagnóstico con columnas reales de <c>diagnosticos</c> y datos de la orden.</summary>
public sealed class DiagnosticoDto
{
    public int IdDiagnostico { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int IdEmpleadoTecnico { get; set; }
    public string NombreTecnico { get; set; } = string.Empty;
    public DateTime FechaHoraInicio { get; set; }
    public DateTime? FechaHoraFin { get; set; }
    public string SintomaConfirmado { get; set; } = string.Empty;
    public string? Conclusion { get; set; }
    public bool RequiereReparacion { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public int TotalFallas { get; set; }
    public int TotalResultados { get; set; }
}

public sealed class DiagnosticoDetalleDto
{
    public DiagnosticoDto Diagnostico { get; set; } = new();
    public IReadOnlyList<DiagnosticoFallaDto> Fallas { get; set; } = Array.Empty<DiagnosticoFallaDto>();
    public IReadOnlyList<ResultadoPruebaDto> Resultados { get; set; } = Array.Empty<ResultadoPruebaDto>();
    public IReadOnlyList<ObservacionDiagnosticoDto> Observaciones { get; set; } =
        Array.Empty<ObservacionDiagnosticoDto>();
    public IReadOnlyList<CotizacionResumenDto> Cotizaciones { get; set; } = Array.Empty<CotizacionResumenDto>();
}

public sealed class DiagnosticoSaveRequest
{
    public int IdOrdenTrabajo { get; set; }
    public int IdEmpleadoTecnico { get; set; }
    public string SintomaConfirmado { get; set; } = string.Empty;
    public bool RequiereReparacion { get; set; } = true;
}

public sealed class DiagnosticoUpdateRequest
{
    public string SintomaConfirmado { get; set; } = string.Empty;
    public string? Conclusion { get; set; }
    public bool RequiereReparacion { get; set; } = true;
    public DateTime? FechaHoraFin { get; set; }
}

public sealed class DiagnosticoEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public string? Conclusion { get; set; }
}

public sealed class DiagnosticoFallaDto
{
    public int IdDiagnosticoFalla { get; set; }
    public int IdDiagnostico { get; set; }
    public int IdFalla { get; set; }
    public string CodigoFalla { get; set; } = string.Empty;
    public string NombreFalla { get; set; } = string.Empty;
    public string SistemaAfectado { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public int? IdResultadoPrueba { get; set; }
    public string? CausaProbable { get; set; }
    public bool Confirmada { get; set; }
    public byte PrioridadReparacion { get; set; }
}

public sealed class DiagnosticoFallaSaveRequest
{
    public int IdFalla { get; set; }
    public int? IdResultadoPrueba { get; set; }
    public string? CausaProbable { get; set; }
    public bool Confirmada { get; set; }
    public byte PrioridadReparacion { get; set; } = 3;
}

public sealed class ResultadoPruebaDto
{
    public int IdResultadoPrueba { get; set; }
    public int IdDiagnostico { get; set; }
    public int IdPruebaDiagnostico { get; set; }
    public string CodigoPrueba { get; set; } = string.Empty;
    public string NombrePrueba { get; set; } = string.Empty;
    public int? IdUnidadMedida { get; set; }
    public string? NombreUnidad { get; set; }
    public string ParametroMedido { get; set; } = string.Empty;
    public decimal? ValorMedido { get; set; }
    public decimal? RangoMinimo { get; set; }
    public decimal? RangoMaximo { get; set; }
    public bool? DentroDeRango { get; set; }
    public string? Observacion { get; set; }
    public DateTime FechaPrueba { get; set; }
}

public sealed class ResultadoPruebaSaveRequest
{
    public int IdPruebaDiagnostico { get; set; }
    public int? IdUnidadMedida { get; set; }
    public string ParametroMedido { get; set; } = string.Empty;
    public decimal? ValorMedido { get; set; }
    public decimal? RangoMinimo { get; set; }
    public decimal? RangoMaximo { get; set; }
    public bool? DentroDeRango { get; set; }
    public string? Observacion { get; set; }
}

public sealed class ObservacionDiagnosticoDto
{
    public int IdObservacionDiagnostico { get; set; }
    public int IdDiagnostico { get; set; }
    public int IdEmpleado { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string TipoObservacion { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public bool VisibleCliente { get; set; }
    public DateTime FechaRegistro { get; set; }
}

public sealed class ObservacionDiagnosticoSaveRequest
{
    public int IdEmpleado { get; set; }
    public string TipoObservacion { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public bool VisibleCliente { get; set; }
}

public sealed class CatalogoFallaDto
{
    public int IdFalla { get; set; }
    public string CodigoFalla { get; set; } = string.Empty;
    public string NombreFalla { get; set; } = string.Empty;
    public string SistemaAfectado { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public bool EsCodigoDtc { get; set; }
    public string? Descripcion { get; set; }
}

public sealed class CatalogoFallaSaveRequest
{
    public string CodigoFalla { get; set; } = string.Empty;
    public string NombreFalla { get; set; } = string.Empty;
    public string SistemaAfectado { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public bool EsCodigoDtc { get; set; }
    public string? Descripcion { get; set; }
}

public sealed class PruebaDiagnosticoDto
{
    public int IdPruebaDiagnostico { get; set; }
    public string CodigoPrueba { get; set; } = string.Empty;
    public string NombrePrueba { get; set; } = string.Empty;
    public string SistemaVehicular { get; set; } = string.Empty;
    public string? Procedimiento { get; set; }
    public string? EquipoRequerido { get; set; }
    public short DuracionEstimadaMin { get; set; }
    public bool Activo { get; set; }
}

public sealed class PruebaDiagnosticoSaveRequest
{
    public string CodigoPrueba { get; set; } = string.Empty;
    public string NombrePrueba { get; set; } = string.Empty;
    public string SistemaVehicular { get; set; } = string.Empty;
    public string? Procedimiento { get; set; }
    public string? EquipoRequerido { get; set; }
    public short DuracionEstimadaMin { get; set; } = 30;
    public bool Activo { get; set; } = true;
}

public sealed class UnidadMedidaDto
{
    public int IdUnidadMedida { get; set; }
    public string ClaveUnidad { get; set; } = string.Empty;
    public string NombreUnidad { get; set; } = string.Empty;
    public string TipoMagnitud { get; set; } = string.Empty;
}

public sealed class ImpuestoDto
{
    public int IdImpuesto { get; set; }
    public string NombreImpuesto { get; set; } = string.Empty;
    public string TipoFactor { get; set; } = string.Empty;
    public decimal Tasa { get; set; }
    public string AplicaA { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
