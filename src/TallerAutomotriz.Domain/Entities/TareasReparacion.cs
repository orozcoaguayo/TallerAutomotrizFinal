using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class TareasReparacion
{
    public int IdTarea { get; set; }

    public int IdOperacion { get; set; }

    public int? IdFalla { get; set; }

    public short Secuencia { get; set; }

    public string DescripcionTarea { get; set; } = null!;

    public decimal HorasEstimadas { get; set; }

    public bool RequiereRefaccion { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<DetalleMovimiento> DetalleMovimientos { get; set; } = new List<DetalleMovimiento>();

    public virtual CatalogoFalla? IdFallaNavigation { get; set; }

    public virtual OperacionesReparacion IdOperacionNavigation { get; set; } = null!;

    public virtual ICollection<TareaEmpleado> TareaEmpleados { get; set; } = new List<TareaEmpleado>();
}
