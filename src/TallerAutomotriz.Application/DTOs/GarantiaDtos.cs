namespace TallerAutomotriz.Application.DTOs;

public sealed class GarantiaDto
{
    public int IdGarantia { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int? IdOrdenServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public string FolioGarantia { get; set; } = string.Empty;
    public string TipoGarantia { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int? KilometrajeLimite { get; set; }
    public string Condiciones { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public IReadOnlyList<ReclamacionGarantiaDto> Reclamaciones { get; set; } = Array.Empty<ReclamacionGarantiaDto>();
}

public sealed class ReclamacionGarantiaDto
{
    public int IdReclamacion { get; set; }
    public int IdGarantia { get; set; }
    public int? IdOrdenTrabajoAtencion { get; set; }
    public int? IdEmpleadoDictamina { get; set; }
    public string? NombreEmpleadoDictamina { get; set; }
    public string DescripcionProblema { get; set; } = string.Empty;
    public int? KilometrajeReclamo { get; set; }
    public string Dictamen { get; set; } = string.Empty;
    public string? JustificacionDictamen { get; set; }
    public DateTime FechaReclamacion { get; set; }
    public DateTime? FechaResolucion { get; set; }
}

public sealed class GarantiaCreateRequest
{
    public int IdOrdenTrabajo { get; set; }
    public int? IdOrdenServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public string TipoGarantia { get; set; } = "mano_obra";
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int? KilometrajeLimite { get; set; }
    public string Condiciones { get; set; } = string.Empty;
}

public sealed class GarantiaEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}

public sealed class ReclamacionCreateRequest
{
    public string DescripcionProblema { get; set; } = string.Empty;
    public int? KilometrajeReclamo { get; set; }
    public int? IdOrdenTrabajoAtencion { get; set; }
}

public sealed class ReclamacionDictamenRequest
{
    public int IdEmpleadoDictamina { get; set; }
    public string Dictamen { get; set; } = string.Empty;
    public string? JustificacionDictamen { get; set; }
}
