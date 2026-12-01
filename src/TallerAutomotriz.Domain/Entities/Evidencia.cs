using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Evidencia
{
    public int IdEvidencia { get; set; }

    public int IdRecepcion { get; set; }

    public int? IdInspeccionResultado { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int IdUsuarioCaptura { get; set; }

    public string TipoArchivo { get; set; } = null!;

    public string ArchivoUrl { get; set; } = null!;

    public string HashSha256 { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaCaptura { get; set; }

    public virtual InspeccionResultado? IdInspeccionResultadoNavigation { get; set; }

    public virtual OrdenesTrabajo? IdOrdenTrabajoNavigation { get; set; }

    public virtual Recepcione IdRecepcionNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioCapturaNavigation { get; set; } = null!;
}
