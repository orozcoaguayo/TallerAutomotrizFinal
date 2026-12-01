using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DiagnosticoPrueba
{
    public int IdPruebaDiagnostico { get; set; }

    public string CodigoPrueba { get; set; } = null!;

    public string NombrePrueba { get; set; } = null!;

    public string SistemaVehicular { get; set; } = null!;

    public string? Procedimiento { get; set; }

    public string? EquipoRequerido { get; set; }

    public short DuracionEstimadaMin { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ResultadosPrueba> ResultadosPruebas { get; set; } = new List<ResultadosPrueba>();
}
