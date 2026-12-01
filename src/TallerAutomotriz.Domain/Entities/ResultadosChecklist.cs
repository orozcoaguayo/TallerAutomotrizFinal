using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ResultadosChecklist
{
    public int IdResultadoChecklist { get; set; }

    public int IdChecklistOrden { get; set; }

    public int IdChecklistItem { get; set; }

    public string Resultado { get; set; } = null!;

    public string? ValorMedido { get; set; }

    public string? Observacion { get; set; }

    public virtual ChecklistReparacion IdChecklistItemNavigation { get; set; } = null!;

    public virtual ChecklistOrden IdChecklistOrdenNavigation { get; set; } = null!;
}
