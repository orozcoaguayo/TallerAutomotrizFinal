using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class TiemposTrabajo
{
    public int IdTiempoTrabajo { get; set; }

    public int IdTareaEmpleado { get; set; }

    public string TipoRegistro { get; set; } = null!;

    public DateTime HoraInicio { get; set; }

    public DateTime? HoraFin { get; set; }

    public string? Observacion { get; set; }

    public virtual TareaEmpleado IdTareaEmpleadoNavigation { get; set; } = null!;
}
