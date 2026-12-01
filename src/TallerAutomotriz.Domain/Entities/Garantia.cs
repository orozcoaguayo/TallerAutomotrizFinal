using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Garantia
{
    public int IdGarantia { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int? IdOrdenServicio { get; set; }

    public int? IdRefaccion { get; set; }

    public string FolioGarantia { get; set; } = null!;

    public string TipoGarantia { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    public int? KilometrajeLimite { get; set; }

    public string Condiciones { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual OrdenServicio? IdOrdenServicioNavigation { get; set; }

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual Refaccione? IdRefaccionNavigation { get; set; }

    public virtual ICollection<ReclamacionesGarantium> ReclamacionesGarantia { get; set; } = new List<ReclamacionesGarantium>();
}
