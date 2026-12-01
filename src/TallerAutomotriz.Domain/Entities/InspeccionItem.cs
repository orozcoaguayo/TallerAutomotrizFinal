using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class InspeccionItem
{
    public int IdInspeccionItem { get; set; }

    public string ClaveItem { get; set; } = null!;

    public string NombreItem { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public bool EsObligatorio { get; set; }

    public short OrdenPresentacion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<InspeccionResultado> InspeccionResultados { get; set; } = new List<InspeccionResultado>();
}
