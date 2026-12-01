using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DiagnosticoFalla
{
    public int IdDiagnosticoFalla { get; set; }

    public int IdDiagnostico { get; set; }

    public int IdFalla { get; set; }

    public int? IdResultadoPrueba { get; set; }

    public string? CausaProbable { get; set; }

    public bool Confirmada { get; set; }

    public byte PrioridadReparacion { get; set; }

    public virtual Diagnostico IdDiagnosticoNavigation { get; set; } = null!;

    public virtual CatalogoFalla IdFallaNavigation { get; set; } = null!;

    public virtual ResultadosPrueba? IdResultadoPruebaNavigation { get; set; }
}
