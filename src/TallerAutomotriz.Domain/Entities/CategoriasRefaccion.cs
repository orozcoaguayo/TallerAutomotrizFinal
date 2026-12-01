using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class CategoriasRefaccion
{
    public int IdCategoriaRefaccion { get; set; }

    public int? IdCategoriaPadre { get; set; }

    public string NombreCategoria { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual CategoriasRefaccion? IdCategoriaPadreNavigation { get; set; }

    public virtual ICollection<CategoriasRefaccion> InverseIdCategoriaPadreNavigation { get; set; } = new List<CategoriasRefaccion>();

    public virtual ICollection<Refaccione> Refacciones { get; set; } = new List<Refaccione>();
}
