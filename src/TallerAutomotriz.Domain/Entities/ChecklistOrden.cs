using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ChecklistOrden
{
    public int IdChecklistOrden { get; set; }

    public int IdOrdenServicio { get; set; }

    public int IdEmpleado { get; set; }

    public string TipoChecklist { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime FechaHora { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual OrdenServicio IdOrdenServicioNavigation { get; set; } = null!;

    public virtual ICollection<ResultadosChecklist> ResultadosChecklists { get; set; } = new List<ResultadosChecklist>();
}
