using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class CatalogoFalla
{
    public int IdFalla { get; set; }

    public string CodigoFalla { get; set; } = null!;

    public string NombreFalla { get; set; } = null!;

    public string SistemaAfectado { get; set; } = null!;

    public string Severidad { get; set; } = null!;

    public bool EsCodigoDtc { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<DiagnosticoFalla> DiagnosticoFallas { get; set; } = new List<DiagnosticoFalla>();

    public virtual ICollection<TareasReparacion> TareasReparacions { get; set; } = new List<TareasReparacion>();
}
