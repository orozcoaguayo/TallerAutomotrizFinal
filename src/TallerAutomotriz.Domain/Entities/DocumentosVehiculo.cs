using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DocumentosVehiculo
{
    public int IdDocumentoVehiculo { get; set; }

    public int IdVehiculo { get; set; }

    public int IdUsuarioRegistro { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string? NumeroDocumento { get; set; }

    public DateOnly? FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string ArchivoUrl { get; set; } = null!;

    public virtual Usuario IdUsuarioRegistroNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
