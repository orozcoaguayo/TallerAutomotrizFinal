using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string TipoPersona { get; set; } = null!;

    public string NombreRazonSocial { get; set; } = null!;

    public string? ApellidoPaterno { get; set; }

    public string? ApellidoMaterno { get; set; }

    public string? Rfc { get; set; }

    public string? RegimenFiscal { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public decimal LimiteCredito { get; set; }

    public bool AceptaAvisoPrivacidad { get; set; }

    public DateTime? FechaAceptacionAviso { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual ICollection<ContactosCliente> ContactosClientes { get; set; } = new List<ContactosCliente>();

    public virtual ICollection<DireccionesCliente> DireccionesClientes { get; set; } = new List<DireccionesCliente>();

    public virtual ICollection<EncuestasSatisfaccion> EncuestasSatisfaccions { get; set; } = new List<EncuestasSatisfaccion>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual ICollection<HistorialPropietario> HistorialPropietarios { get; set; } = new List<HistorialPropietario>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<Recepcione> Recepciones { get; set; } = new List<Recepcione>();

    public virtual ICollection<RecordatoriosCliente> RecordatoriosClientes { get; set; } = new List<RecordatoriosCliente>();

    public virtual ICollection<SeguimientosCliente> SeguimientosClientes { get; set; } = new List<SeguimientosCliente>();
}
