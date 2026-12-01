using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public int? IdEmpleado { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string CorreoElectronico { get; set; } = null!;

    public string ContrasenaHash { get; set; } = null!;

    public string AlgoritmoHash { get; set; } = null!;

    public short IntentosFallidos { get; set; }

    public DateTime? BloqueadoHasta { get; set; }

    public bool RequiereCambioClave { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<BitacoraAcceso> BitacoraAccesos { get; set; } = new List<BitacoraAcceso>();

    public virtual ICollection<BitacoraCambio> BitacoraCambios { get; set; } = new List<BitacoraCambio>();

    public virtual ICollection<DocumentosVehiculo> DocumentosVehiculos { get; set; } = new List<DocumentosVehiculo>();

    public virtual ICollection<Evidencia> Evidencia { get; set; } = new List<Evidencia>();

    public virtual ICollection<HistorialEstadoOrden> HistorialEstadoOrdens { get; set; } = new List<HistorialEstadoOrden>();

    public virtual ICollection<HistorialReparacion> HistorialReparacions { get; set; } = new List<HistorialReparacion>();

    public virtual Empleado? IdEmpleadoNavigation { get; set; }

    public virtual ICollection<IntentosAcceso> IntentosAccesos { get; set; } = new List<IntentosAcceso>();

    public virtual ICollection<Sesione> Sesiones { get; set; } = new List<Sesione>();

    public virtual ICollection<UsuarioRol> UsuarioRolIdUsuarioAsignoNavigations { get; set; } = new List<UsuarioRol>();

    public virtual ICollection<UsuarioRol> UsuarioRolIdUsuarioNavigations { get; set; } = new List<UsuarioRol>();
}
