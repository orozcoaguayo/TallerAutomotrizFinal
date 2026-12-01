using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Vehiculo
{
    /// <summary>
    /// Un vehículo puede tener varios dueños a lo largo del tiempo. El scaffold generó
    /// una navegación singular por el índice único filtrado de vigentes; esta colección
    /// corrige la cardinalidad del modelo sin modificar la base de datos.
    /// </summary>
    public virtual ICollection<HistorialPropietario> HistorialPropietarios { get; set; }
        = new List<HistorialPropietario>();
}
