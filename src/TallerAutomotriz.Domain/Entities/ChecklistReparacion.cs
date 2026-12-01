using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ChecklistReparacion
{
    public int IdChecklistItem { get; set; }

    public int? IdServicio { get; set; }

    public string ClavePunto { get; set; } = null!;

    public string DescripcionPunto { get; set; } = null!;

    public string TipoVerificacion { get; set; } = null!;

    public string ValorEsperado { get; set; } = null!;

    public bool EsCritico { get; set; }

    public bool Activo { get; set; }

    public virtual CatalogoServicio? IdServicioNavigation { get; set; }

    public virtual ICollection<ResultadosChecklist> ResultadosChecklists { get; set; } = new List<ResultadosChecklist>();
}
