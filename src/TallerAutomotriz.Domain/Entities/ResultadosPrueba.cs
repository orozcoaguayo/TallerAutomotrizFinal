using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ResultadosPrueba
{
    public int IdResultadoPrueba { get; set; }

    public int IdDiagnostico { get; set; }

    public int IdPruebaDiagnostico { get; set; }

    public int? IdUnidadMedida { get; set; }

    public string ParametroMedido { get; set; } = null!;

    public decimal? ValorMedido { get; set; }

    public decimal? RangoMinimo { get; set; }

    public decimal? RangoMaximo { get; set; }

    public bool? DentroDeRango { get; set; }

    public string? Observacion { get; set; }

    public DateTime FechaPrueba { get; set; }

    public virtual ICollection<DiagnosticoFalla> DiagnosticoFallas { get; set; } = new List<DiagnosticoFalla>();

    public virtual Diagnostico IdDiagnosticoNavigation { get; set; } = null!;

    public virtual DiagnosticoPrueba IdPruebaDiagnosticoNavigation { get; set; } = null!;

    public virtual UnidadesMedidum? IdUnidadMedidaNavigation { get; set; }
}
