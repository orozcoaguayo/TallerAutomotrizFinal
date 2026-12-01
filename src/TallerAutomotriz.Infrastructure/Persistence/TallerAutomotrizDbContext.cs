using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Domain.Entities;

namespace TallerAutomotriz.Infrastructure.Persistence;

public partial class TallerAutomotrizDbContext : DbContext
{
    public TallerAutomotrizDbContext(DbContextOptions<TallerAutomotrizDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AjustesInventario> AjustesInventarios { get; set; }

    public virtual DbSet<Almacene> Almacenes { get; set; }

    public virtual DbSet<AsignacionesOrden> AsignacionesOrdens { get; set; }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<AutorizacionesCliente> AutorizacionesClientes { get; set; }

    public virtual DbSet<AutorizacionesCotizacion> AutorizacionesCotizacions { get; set; }

    public virtual DbSet<BitacoraAcceso> BitacoraAccesos { get; set; }

    public virtual DbSet<BitacoraCambio> BitacoraCambios { get; set; }

    public virtual DbSet<Caja> Cajas { get; set; }

    public virtual DbSet<CatalogoFalla> CatalogoFallas { get; set; }

    public virtual DbSet<CatalogoServicio> CatalogoServicios { get; set; }

    public virtual DbSet<CategoriasRefaccion> CategoriasRefaccions { get; set; }

    public virtual DbSet<CertificacionesEmpleado> CertificacionesEmpleados { get; set; }

    public virtual DbSet<ChecklistOrden> ChecklistOrdens { get; set; }

    public virtual DbSet<ChecklistReparacion> ChecklistReparacions { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<CitaServicio> CitaServicios { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<ContactosCliente> ContactosClientes { get; set; }

    public virtual DbSet<ContactosProveedor> ContactosProveedors { get; set; }

    public virtual DbSet<Cotizacione> Cotizaciones { get; set; }

    public virtual DbSet<DetalleAjuste> DetalleAjustes { get; set; }

    public virtual DbSet<DetalleCotizacion> DetalleCotizacions { get; set; }

    public virtual DbSet<DetalleFactura> DetalleFacturas { get; set; }

    public virtual DbSet<DetalleMovimiento> DetalleMovimientos { get; set; }

    public virtual DbSet<DetalleOrdenCompra> DetalleOrdenCompras { get; set; }

    public virtual DbSet<DetallePago> DetallePagos { get; set; }

    public virtual DbSet<DetalleRecepcionCompra> DetalleRecepcionCompras { get; set; }

    public virtual DbSet<DetalleRequisicion> DetalleRequisicions { get; set; }

    public virtual DbSet<DetalleReserva> DetalleReservas { get; set; }

    public virtual DbSet<DevolucionesProveedor> DevolucionesProveedors { get; set; }

    public virtual DbSet<Diagnostico> Diagnosticos { get; set; }

    public virtual DbSet<DiagnosticoFalla> DiagnosticoFallas { get; set; }

    public virtual DbSet<DiagnosticoPrueba> DiagnosticoPruebas { get; set; }

    public virtual DbSet<DireccionesCliente> DireccionesClientes { get; set; }

    public virtual DbSet<DocumentosVehiculo> DocumentosVehiculos { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<EmpleadoEspecialidad> EmpleadoEspecialidads { get; set; }

    public virtual DbSet<EncuestasSatisfaccion> EncuestasSatisfaccions { get; set; }

    public virtual DbSet<Especialidade> Especialidades { get; set; }

    public virtual DbSet<EstadosOrden> EstadosOrdens { get; set; }

    public virtual DbSet<Evidencia> Evidencias { get; set; }

    public virtual DbSet<Existencia> Existencias { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<FacturasProveedor> FacturasProveedors { get; set; }

    public virtual DbSet<FirmasAutorizacion> FirmasAutorizacions { get; set; }

    public virtual DbSet<Garantia> Garantias { get; set; }

    public virtual DbSet<HistorialEstadoOrden> HistorialEstadoOrdens { get; set; }

    public virtual DbSet<HistorialKilometraje> HistorialKilometrajes { get; set; }

    public virtual DbSet<HistorialPropietario> HistorialPropietarios { get; set; }

    public virtual DbSet<HistorialReparacion> HistorialReparacions { get; set; }

    public virtual DbSet<HorariosEmpleado> HorariosEmpleados { get; set; }

    public virtual DbSet<Impuesto> Impuestos { get; set; }

    public virtual DbSet<InspeccionItem> InspeccionItems { get; set; }

    public virtual DbSet<InspeccionResultado> InspeccionResultados { get; set; }

    public virtual DbSet<Inspeccione> Inspecciones { get; set; }

    public virtual DbSet<IntentosAcceso> IntentosAccesos { get; set; }

    public virtual DbSet<MantenimientosProgramado> MantenimientosProgramados { get; set; }

    public virtual DbSet<MarcasVehiculo> MarcasVehiculos { get; set; }

    public virtual DbSet<MetodosPago> MetodosPagos { get; set; }

    public virtual DbSet<ModelosVehiculo> ModelosVehiculos { get; set; }

    public virtual DbSet<MovimientosCaja> MovimientosCajas { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<ObservacionesDiagnostico> ObservacionesDiagnosticos { get; set; }

    public virtual DbSet<OperacionesReparacion> OperacionesReparacions { get; set; }

    public virtual DbSet<OrdenServicio> OrdenServicios { get; set; }

    public virtual DbSet<OrdenesCompra> OrdenesCompras { get; set; }

    public virtual DbSet<OrdenesTrabajo> OrdenesTrabajos { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<PagosProveedor> PagosProveedors { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<PruebasCalidad> PruebasCalidads { get; set; }

    public virtual DbSet<Puesto> Puestos { get; set; }

    public virtual DbSet<Recepcione> Recepciones { get; set; }

    public virtual DbSet<RecepcionesCompra> RecepcionesCompras { get; set; }

    public virtual DbSet<ReclamacionesGarantium> ReclamacionesGarantia { get; set; }

    public virtual DbSet<RecordatoriosCliente> RecordatoriosClientes { get; set; }

    public virtual DbSet<Refaccione> Refacciones { get; set; }

    public virtual DbSet<RequisicionesRefaccione> RequisicionesRefacciones { get; set; }

    public virtual DbSet<ReservasRefaccione> ReservasRefacciones { get; set; }

    public virtual DbSet<ResultadosChecklist> ResultadosChecklists { get; set; }

    public virtual DbSet<ResultadosPrueba> ResultadosPruebas { get; set; }

    public virtual DbSet<RolPermiso> RolPermisos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SeguimientosCliente> SeguimientosClientes { get; set; }

    public virtual DbSet<Sesione> Sesiones { get; set; }

    public virtual DbSet<TareaEmpleado> TareaEmpleados { get; set; }

    public virtual DbSet<TareasReparacion> TareasReparacions { get; set; }

    public virtual DbSet<TiemposTrabajo> TiemposTrabajos { get; set; }

    public virtual DbSet<TiposVehiculo> TiposVehiculos { get; set; }

    public virtual DbSet<Turno> Turnos { get; set; }

    public virtual DbSet<TurnosCaja> TurnosCajas { get; set; }

    public virtual DbSet<UbicacionesAlmacen> UbicacionesAlmacens { get; set; }

    public virtual DbSet<UnidadesMedidum> UnidadesMedida { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioRol> UsuarioRols { get; set; }

    public virtual DbSet<VacacionesEmpleado> VacacionesEmpleados { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    public virtual DbSet<VersionesCotizacion> VersionesCotizacions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AjustesInventario>(entity =>
        {
            entity.HasKey(e => e.IdAjuste);

            entity.ToTable("ajustes_inventario");

            entity.HasIndex(e => e.IdAlmacen, "IX_ajustes_inventario_id_almacen");

            entity.HasIndex(e => e.IdEmpleadoAutoriza, "IX_ajustes_inventario_id_empleado_autoriza");

            entity.HasIndex(e => e.IdEmpleadoResponsable, "IX_ajustes_inventario_id_empleado_responsable");

            entity.Property(e => e.IdAjuste).HasColumnName("id_ajuste");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("borrador")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaAjuste)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_ajuste");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.IdEmpleadoAutoriza).HasColumnName("id_empleado_autoriza");
            entity.Property(e => e.IdEmpleadoResponsable).HasColumnName("id_empleado_responsable");
            entity.Property(e => e.Motivo)
                .HasMaxLength(300)
                .HasColumnName("motivo");
            entity.Property(e => e.TipoAjuste)
                .HasMaxLength(20)
                .HasColumnName("tipo_ajuste");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.AjustesInventarios)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ajustes_inventario_id_almacen");

            entity.HasOne(d => d.IdEmpleadoAutorizaNavigation).WithMany(p => p.AjustesInventarioIdEmpleadoAutorizaNavigations)
                .HasForeignKey(d => d.IdEmpleadoAutoriza)
                .HasConstraintName("FK_ajustes_inventario_id_empleado_autoriza");

            entity.HasOne(d => d.IdEmpleadoResponsableNavigation).WithMany(p => p.AjustesInventarioIdEmpleadoResponsableNavigations)
                .HasForeignKey(d => d.IdEmpleadoResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ajustes_inventario_id_empleado_responsable");
        });

        modelBuilder.Entity<Almacene>(entity =>
        {
            entity.HasKey(e => e.IdAlmacen);

            entity.ToTable("almacenes");

            entity.HasIndex(e => e.IdEmpleadoResponsable, "IX_almacenes_id_empleado_responsable");

            entity.HasIndex(e => e.ClaveAlmacen, "uq_almacenes_clave_almacen").IsUnique();

            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.ClaveAlmacen)
                .HasMaxLength(10)
                .HasColumnName("clave_almacen");
            entity.Property(e => e.DireccionFisica)
                .HasMaxLength(150)
                .HasColumnName("direccion_fisica");
            entity.Property(e => e.IdEmpleadoResponsable).HasColumnName("id_empleado_responsable");
            entity.Property(e => e.NombreAlmacen)
                .HasMaxLength(60)
                .HasColumnName("nombre_almacen");
            entity.Property(e => e.TipoAlmacen)
                .HasMaxLength(15)
                .HasColumnName("tipo_almacen");

            entity.HasOne(d => d.IdEmpleadoResponsableNavigation).WithMany(p => p.Almacenes)
                .HasForeignKey(d => d.IdEmpleadoResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_almacenes_id_empleado_responsable");
        });

        modelBuilder.Entity<AsignacionesOrden>(entity =>
        {
            entity.HasKey(e => e.IdAsignacionOrden);

            entity.ToTable("asignaciones_orden");

            entity.HasIndex(e => e.IdEmpleado, "IX_asignaciones_orden_id_empleado");

            entity.HasIndex(e => new { e.IdOrdenTrabajo, e.IdEmpleado, e.RolAsignacion }, "uq_asignaciones_orden_asig").IsUnique();

            entity.Property(e => e.IdAsignacionOrden).HasColumnName("id_asignacion_orden");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_asignacion");
            entity.Property(e => e.FechaLiberacion)
                .HasPrecision(0)
                .HasColumnName("fecha_liberacion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.RolAsignacion)
                .HasMaxLength(20)
                .HasColumnName("rol_asignacion");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.AsignacionesOrdens)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_asignaciones_orden_id_empleado");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.AsignacionesOrdens)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_asignaciones_orden_id_orden_trabajo");
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.IdAsistencia);

            entity.ToTable("asistencias");

            entity.HasIndex(e => new { e.IdEmpleado, e.Fecha }, "uq_asistencias_asis").IsUnique();

            entity.Property(e => e.IdAsistencia).HasColumnName("id_asistencia");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasColumnName("estatus");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.HoraEntrada)
                .HasPrecision(0)
                .HasColumnName("hora_entrada");
            entity.Property(e => e.HoraSalida)
                .HasPrecision(0)
                .HasColumnName("hora_salida");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.MinutosRetardo).HasColumnName("minutos_retardo");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_asistencias_id_empleado");
        });

        modelBuilder.Entity<AutorizacionesCliente>(entity =>
        {
            entity.HasKey(e => e.IdAutorizacionCliente);

            entity.ToTable("autorizaciones_cliente");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_autorizaciones_cliente_id_orden_trabajo");

            entity.Property(e => e.IdAutorizacionCliente).HasColumnName("id_autorizacion_cliente");
            entity.Property(e => e.Comentario)
                .HasMaxLength(300)
                .HasColumnName("comentario");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaRespuesta)
                .HasPrecision(0)
                .HasColumnName("fecha_respuesta");
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.Medio)
                .HasMaxLength(15)
                .HasColumnName("medio");
            entity.Property(e => e.NombreAutoriza)
                .HasMaxLength(100)
                .HasColumnName("nombre_autoriza");
            entity.Property(e => e.TipoAutorizacion)
                .HasMaxLength(25)
                .HasColumnName("tipo_autorizacion");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.AutorizacionesClientes)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_autorizaciones_cliente_id_orden_trabajo");
        });

        modelBuilder.Entity<AutorizacionesCotizacion>(entity =>
        {
            entity.HasKey(e => e.IdAutorizacionCotizacion);

            entity.ToTable("autorizaciones_cotizacion");

            entity.HasIndex(e => e.IdVersionCotizacion, "IX_autorizaciones_cotizacion_id_version_cotizacion");

            entity.HasIndex(e => e.IdAutorizacionCliente, "uq_autorizaciones_cotizacion_id_autorizacion_cliente").IsUnique();

            entity.Property(e => e.IdAutorizacionCotizacion).HasColumnName("id_autorizacion_cotizacion");
            entity.Property(e => e.AlcanceAprobado)
                .HasMaxLength(300)
                .HasColumnName("alcance_aprobado");
            entity.Property(e => e.Decision)
                .HasMaxLength(15)
                .HasColumnName("decision");
            entity.Property(e => e.FechaDecision)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_decision");
            entity.Property(e => e.IdAutorizacionCliente).HasColumnName("id_autorizacion_cliente");
            entity.Property(e => e.IdVersionCotizacion).HasColumnName("id_version_cotizacion");
            entity.Property(e => e.NombreQuienAutoriza)
                .HasMaxLength(100)
                .HasColumnName("nombre_quien_autoriza");

            entity.HasOne(d => d.IdAutorizacionClienteNavigation).WithOne(p => p.AutorizacionesCotizacion)
                .HasForeignKey<AutorizacionesCotizacion>(d => d.IdAutorizacionCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_autorizaciones_cotizacion_id_autorizacion_cliente");

            entity.HasOne(d => d.IdVersionCotizacionNavigation).WithMany(p => p.AutorizacionesCotizacions)
                .HasForeignKey(d => d.IdVersionCotizacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_autorizaciones_cotizacion_id_version_cotizacion");
        });

        modelBuilder.Entity<BitacoraAcceso>(entity =>
        {
            entity.HasKey(e => e.IdBitacoraAcceso);

            entity.ToTable("bitacora_acceso");

            entity.HasIndex(e => e.IdSesion, "IX_bitacora_acceso_id_sesion");

            entity.HasIndex(e => e.IdUsuario, "IX_bitacora_acceso_id_usuario");

            entity.Property(e => e.IdBitacoraAcceso).HasColumnName("id_bitacora_acceso");
            entity.Property(e => e.Detalle)
                .HasMaxLength(300)
                .HasColumnName("detalle");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("direccion_ip");
            entity.Property(e => e.Evento)
                .HasMaxLength(30)
                .HasColumnName("evento");
            entity.Property(e => e.FechaEvento)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_evento");
            entity.Property(e => e.IdSesion).HasColumnName("id_sesion");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.ModuloAccedido)
                .HasMaxLength(60)
                .HasColumnName("modulo_accedido");

            entity.HasOne(d => d.IdSesionNavigation).WithMany(p => p.BitacoraAccesos)
                .HasForeignKey(d => d.IdSesion)
                .HasConstraintName("FK_bitacora_acceso_id_sesion");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.BitacoraAccesos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_bitacora_acceso_id_usuario");
        });

        modelBuilder.Entity<BitacoraCambio>(entity =>
        {
            entity.HasKey(e => e.IdBitacoraCambio);

            entity.ToTable("bitacora_cambios");

            entity.HasIndex(e => e.IdUsuario, "IX_bitacora_cambios_id_usuario");

            entity.Property(e => e.IdBitacoraCambio).HasColumnName("id_bitacora_cambio");
            entity.Property(e => e.Accion)
                .HasMaxLength(10)
                .HasColumnName("accion");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("direccion_ip");
            entity.Property(e => e.FechaCambio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_cambio");
            entity.Property(e => e.IdRegistro)
                .HasMaxLength(40)
                .HasColumnName("id_registro");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.TablaAfectada)
                .HasMaxLength(64)
                .HasColumnName("tabla_afectada");
            entity.Property(e => e.ValoresAnteriores).HasColumnName("valores_anteriores");
            entity.Property(e => e.ValoresNuevos).HasColumnName("valores_nuevos");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.BitacoraCambios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_bitacora_cambios_id_usuario");
        });

        modelBuilder.Entity<Caja>(entity =>
        {
            entity.HasKey(e => e.IdCaja);

            entity.ToTable("cajas");

            entity.HasIndex(e => e.ClaveCaja, "uq_cajas_clave_caja").IsUnique();

            entity.Property(e => e.IdCaja).HasColumnName("id_caja");
            entity.Property(e => e.Activa)
                .HasDefaultValue(true)
                .HasColumnName("activa");
            entity.Property(e => e.ClaveCaja)
                .HasMaxLength(10)
                .HasColumnName("clave_caja");
            entity.Property(e => e.FondoFijo)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("fondo_fijo");
            entity.Property(e => e.NombreCaja)
                .HasMaxLength(50)
                .HasColumnName("nombre_caja");
            entity.Property(e => e.UbicacionFisica)
                .HasMaxLength(60)
                .HasColumnName("ubicacion_fisica");
        });

        modelBuilder.Entity<CatalogoFalla>(entity =>
        {
            entity.HasKey(e => e.IdFalla);

            entity.ToTable("catalogo_fallas");

            entity.HasIndex(e => e.CodigoFalla, "uq_catalogo_fallas_codigo_falla").IsUnique();

            entity.Property(e => e.IdFalla).HasColumnName("id_falla");
            entity.Property(e => e.CodigoFalla)
                .HasMaxLength(20)
                .HasColumnName("codigo_falla");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsCodigoDtc).HasColumnName("es_codigo_dtc");
            entity.Property(e => e.NombreFalla)
                .HasMaxLength(120)
                .HasColumnName("nombre_falla");
            entity.Property(e => e.Severidad)
                .HasMaxLength(10)
                .HasColumnName("severidad");
            entity.Property(e => e.SistemaAfectado)
                .HasMaxLength(20)
                .HasColumnName("sistema_afectado");
        });

        modelBuilder.Entity<CatalogoServicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio);

            entity.ToTable("catalogo_servicios");

            entity.HasIndex(e => e.IdEspecialidad, "IX_catalogo_servicios_id_especialidad");

            entity.HasIndex(e => e.IdImpuesto, "IX_catalogo_servicios_id_impuesto");

            entity.HasIndex(e => e.CodigoServicio, "uq_catalogo_servicios_codigo_servicio").IsUnique();

            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CodigoServicio)
                .HasMaxLength(20)
                .HasColumnName("codigo_servicio");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.GarantiaDias).HasColumnName("garantia_dias");
            entity.Property(e => e.HorasEstandar)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("horas_estandar");
            entity.Property(e => e.IdEspecialidad).HasColumnName("id_especialidad");
            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.NombreServicio)
                .HasMaxLength(120)
                .HasColumnName("nombre_servicio");
            entity.Property(e => e.PeriodicidadKm).HasColumnName("periodicidad_km");
            entity.Property(e => e.PrecioBase)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("precio_base");

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.CatalogoServicios)
                .HasForeignKey(d => d.IdEspecialidad)
                .HasConstraintName("FK_catalogo_servicios_id_especialidad");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.CatalogoServicios)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_catalogo_servicios_id_impuesto");
        });

        modelBuilder.Entity<CategoriasRefaccion>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaRefaccion);

            entity.ToTable("categorias_refaccion");

            entity.HasIndex(e => e.IdCategoriaPadre, "IX_categorias_refaccion_id_categoria_padre");

            entity.HasIndex(e => e.NombreCategoria, "uq_categorias_refaccion_nombre_categoria").IsUnique();

            entity.Property(e => e.IdCategoriaRefaccion).HasColumnName("id_categoria_refaccion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdCategoriaPadre).HasColumnName("id_categoria_padre");
            entity.Property(e => e.NombreCategoria)
                .HasMaxLength(60)
                .HasColumnName("nombre_categoria");

            entity.HasOne(d => d.IdCategoriaPadreNavigation).WithMany(p => p.InverseIdCategoriaPadreNavigation)
                .HasForeignKey(d => d.IdCategoriaPadre)
                .HasConstraintName("FK_categorias_refaccion_id_categoria_padre");
        });

        modelBuilder.Entity<CertificacionesEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdCertificacion);

            entity.ToTable("certificaciones_empleado");

            entity.HasIndex(e => e.IdEmpleado, "IX_certificaciones_empleado_id_empleado");

            entity.HasIndex(e => e.IdEspecialidad, "IX_certificaciones_empleado_id_especialidad");

            entity.Property(e => e.IdCertificacion).HasColumnName("id_certificacion");
            entity.Property(e => e.ArchivoUrl)
                .HasMaxLength(300)
                .HasColumnName("archivo_url");
            entity.Property(e => e.EntidadEmisora)
                .HasMaxLength(100)
                .HasColumnName("entidad_emisora");
            entity.Property(e => e.FechaEmision).HasColumnName("fecha_emision");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.Folio)
                .HasMaxLength(40)
                .HasColumnName("folio");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdEspecialidad).HasColumnName("id_especialidad");
            entity.Property(e => e.NombreCertificacion)
                .HasMaxLength(100)
                .HasColumnName("nombre_certificacion");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.CertificacionesEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_certificaciones_empleado_id_empleado");

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.CertificacionesEmpleados)
                .HasForeignKey(d => d.IdEspecialidad)
                .HasConstraintName("FK_certificaciones_empleado_id_especialidad");
        });

        modelBuilder.Entity<ChecklistOrden>(entity =>
        {
            entity.HasKey(e => e.IdChecklistOrden);

            entity.ToTable("checklist_orden");

            entity.HasIndex(e => e.IdEmpleado, "IX_checklist_orden_id_empleado");

            entity.HasIndex(e => e.IdOrdenServicio, "IX_checklist_orden_id_orden_servicio");

            entity.Property(e => e.IdChecklistOrden).HasColumnName("id_checklist_orden");
            entity.Property(e => e.Estatus)
                .HasMaxLength(20)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaHora)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .HasColumnName("observaciones");
            entity.Property(e => e.TipoChecklist)
                .HasMaxLength(15)
                .HasColumnName("tipo_checklist");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.ChecklistOrdens)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_checklist_orden_id_empleado");

            entity.HasOne(d => d.IdOrdenServicioNavigation).WithMany(p => p.ChecklistOrdens)
                .HasForeignKey(d => d.IdOrdenServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_checklist_orden_id_orden_servicio");
        });

        modelBuilder.Entity<ChecklistReparacion>(entity =>
        {
            entity.HasKey(e => e.IdChecklistItem);

            entity.ToTable("checklist_reparacion");

            entity.HasIndex(e => e.IdServicio, "IX_checklist_reparacion_id_servicio");

            entity.HasIndex(e => e.ClavePunto, "uq_checklist_reparacion_clave_punto").IsUnique();

            entity.Property(e => e.IdChecklistItem).HasColumnName("id_checklist_item");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.ClavePunto)
                .HasMaxLength(20)
                .HasColumnName("clave_punto");
            entity.Property(e => e.DescripcionPunto)
                .HasMaxLength(200)
                .HasColumnName("descripcion_punto");
            entity.Property(e => e.EsCritico).HasColumnName("es_critico");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.TipoVerificacion)
                .HasMaxLength(15)
                .HasColumnName("tipo_verificacion");
            entity.Property(e => e.ValorEsperado)
                .HasMaxLength(80)
                .HasColumnName("valor_esperado");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.ChecklistReparacions)
                .HasForeignKey(d => d.IdServicio)
                .HasConstraintName("FK_checklist_reparacion_id_servicio");
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasKey(e => e.IdCita);

            entity.ToTable("citas");

            entity.HasIndex(e => e.FechaHoraProgramada, "IX_citas_fecha_programada");

            entity.HasIndex(e => e.IdCliente, "IX_citas_id_cliente");

            entity.HasIndex(e => e.IdEmpleadoAsesor, "IX_citas_id_empleado_asesor");

            entity.HasIndex(e => e.IdVehiculo, "IX_citas_id_vehiculo");

            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.Canal)
                .HasMaxLength(15)
                .HasColumnName("canal");
            entity.Property(e => e.DuracionEstimadaMin).HasColumnName("duracion_estimada_min");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("programada")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaHoraProgramada)
                .HasPrecision(0)
                .HasColumnName("fecha_hora_programada");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdEmpleadoAsesor).HasColumnName("id_empleado_asesor");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.MotivoCancelacion)
                .HasMaxLength(200)
                .HasColumnName("motivo_cancelacion");
            entity.Property(e => e.MotivoVisita)
                .HasMaxLength(250)
                .HasColumnName("motivo_visita");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_citas_id_cliente");

            entity.HasOne(d => d.IdEmpleadoAsesorNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdEmpleadoAsesor)
                .HasConstraintName("FK_citas_id_empleado_asesor");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_citas_id_vehiculo");
        });

        modelBuilder.Entity<CitaServicio>(entity =>
        {
            entity.HasKey(e => new { e.IdCita, e.IdServicio });

            entity.ToTable("cita_servicios");

            entity.HasIndex(e => e.IdServicio, "IX_cita_servicios_id_servicio");

            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.CitaServicios)
                .HasForeignKey(d => d.IdCita)
                .HasConstraintName("FK_cita_servicios_id_cita");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.CitaServicios)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_cita_servicios_id_servicio");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente);

            entity.ToTable("clientes");

            entity.HasIndex(e => e.Rfc, "uq_clientes_rfc")
                .IsUnique()
                .HasFilter("([rfc] IS NOT NULL)");

            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.AceptaAvisoPrivacidad).HasColumnName("acepta_aviso_privacidad");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.FechaAceptacionAviso)
                .HasPrecision(0)
                .HasColumnName("fecha_aceptacion_aviso");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.LimiteCredito)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("limite_credito");
            entity.Property(e => e.NombreRazonSocial)
                .HasMaxLength(150)
                .HasColumnName("nombre_razon_social");
            entity.Property(e => e.RegimenFiscal)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("regimen_fiscal");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("rfc");
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(10)
                .HasColumnName("tipo_persona");
        });

        modelBuilder.Entity<ContactosCliente>(entity =>
        {
            entity.HasKey(e => e.IdContactoCliente);

            entity.ToTable("contactos_cliente");

            entity.HasIndex(e => new { e.IdCliente, e.ValorContacto }, "uq_contactos_cliente_cli_val").IsUnique();

            entity.Property(e => e.IdContactoCliente).HasColumnName("id_contacto_cliente");
            entity.Property(e => e.AceptaNotificaciones)
                .HasDefaultValue(true)
                .HasColumnName("acepta_notificaciones");
            entity.Property(e => e.EsPrincipal).HasColumnName("es_principal");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.NombreContacto)
                .HasMaxLength(100)
                .HasColumnName("nombre_contacto");
            entity.Property(e => e.TipoContacto)
                .HasMaxLength(15)
                .HasColumnName("tipo_contacto");
            entity.Property(e => e.ValorContacto)
                .HasMaxLength(150)
                .HasColumnName("valor_contacto");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.ContactosClientes)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK_contactos_cliente_id_cliente");
        });

        modelBuilder.Entity<ContactosProveedor>(entity =>
        {
            entity.HasKey(e => e.IdContactoProveedor);

            entity.ToTable("contactos_proveedor");

            entity.HasIndex(e => e.IdProveedor, "IX_contactos_proveedor_id_proveedor");

            entity.Property(e => e.IdContactoProveedor).HasColumnName("id_contacto_proveedor");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.EsPrincipal).HasColumnName("es_principal");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.NombreContacto)
                .HasMaxLength(100)
                .HasColumnName("nombre_contacto");
            entity.Property(e => e.Puesto)
                .HasMaxLength(60)
                .HasColumnName("puesto");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.ContactosProveedors)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK_contactos_proveedor_id_proveedor");
        });

        modelBuilder.Entity<Cotizacione>(entity =>
        {
            entity.HasKey(e => e.IdCotizacion);

            entity.ToTable("cotizaciones");

            entity.HasIndex(e => e.IdDiagnostico, "IX_cotizaciones_id_diagnostico");

            entity.HasIndex(e => e.IdEmpleadoElabora, "IX_cotizaciones_id_empleado_elabora");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_cotizaciones_id_orden_trabajo");

            entity.HasIndex(e => e.FolioCotizacion, "uq_cotizaciones_folio_cotizacion").IsUnique();

            entity.Property(e => e.IdCotizacion).HasColumnName("id_cotizacion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("borrador")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FolioCotizacion)
                .HasMaxLength(20)
                .HasColumnName("folio_cotizacion");
            entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
            entity.Property(e => e.IdEmpleadoElabora).HasColumnName("id_empleado_elabora");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.Notas)
                .HasMaxLength(500)
                .HasColumnName("notas");

            entity.HasOne(d => d.IdDiagnosticoNavigation).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.IdDiagnostico)
                .HasConstraintName("FK_cotizaciones_id_diagnostico");

            entity.HasOne(d => d.IdEmpleadoElaboraNavigation).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.IdEmpleadoElabora)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_cotizaciones_id_empleado_elabora");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_cotizaciones_id_orden_trabajo");
        });

        modelBuilder.Entity<DetalleAjuste>(entity =>
        {
            entity.HasKey(e => e.IdDetalleAjuste);

            entity.ToTable("detalle_ajuste");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_ajuste_id_refaccion");

            entity.HasIndex(e => e.IdUbicacion, "IX_detalle_ajuste_id_ubicacion");

            entity.HasIndex(e => new { e.IdAjuste, e.IdRefaccion, e.IdUbicacion }, "uq_detalle_ajuste_da").IsUnique();

            entity.Property(e => e.IdDetalleAjuste).HasColumnName("id_detalle_ajuste");
            entity.Property(e => e.CantidadFisica)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_fisica");
            entity.Property(e => e.CantidadSistema)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_sistema");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.IdAjuste).HasColumnName("id_ajuste");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");

            entity.HasOne(d => d.IdAjusteNavigation).WithMany(p => p.DetalleAjustes)
                .HasForeignKey(d => d.IdAjuste)
                .HasConstraintName("FK_detalle_ajuste_id_ajuste");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleAjustes)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_ajuste_id_refaccion");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.DetalleAjustes)
                .HasForeignKey(d => d.IdUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_ajuste_id_ubicacion");
        });

        modelBuilder.Entity<DetalleCotizacion>(entity =>
        {
            entity.HasKey(e => e.IdDetalleCotizacion);

            entity.ToTable("detalle_cotizacion");

            entity.HasIndex(e => e.IdImpuesto, "IX_detalle_cotizacion_id_impuesto");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_cotizacion_id_refaccion");

            entity.HasIndex(e => e.IdServicio, "IX_detalle_cotizacion_id_servicio");

            entity.HasIndex(e => e.IdVersionCotizacion, "IX_detalle_cotizacion_id_version_cotizacion");

            entity.Property(e => e.IdDetalleCotizacion).HasColumnName("id_detalle_cotizacion");
            entity.Property(e => e.Cantidad)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.DescripcionConcepto)
                .HasMaxLength(200)
                .HasColumnName("descripcion_concepto");
            entity.Property(e => e.DescuentoPct)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("descuento_pct");
            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.IdVersionCotizacion).HasColumnName("id_version_cotizacion");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("precio_unitario");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.DetalleCotizacions)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_cotizacion_id_impuesto");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleCotizacions)
                .HasForeignKey(d => d.IdRefaccion)
                .HasConstraintName("FK_detalle_cotizacion_id_refaccion");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.DetalleCotizacions)
                .HasForeignKey(d => d.IdServicio)
                .HasConstraintName("FK_detalle_cotizacion_id_servicio");

            entity.HasOne(d => d.IdVersionCotizacionNavigation).WithMany(p => p.DetalleCotizacions)
                .HasForeignKey(d => d.IdVersionCotizacion)
                .HasConstraintName("FK_detalle_cotizacion_id_version_cotizacion");
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.HasKey(e => e.IdDetalleFactura);

            entity.ToTable("detalle_factura");

            entity.HasIndex(e => e.IdFactura, "IX_detalle_factura_id_factura");

            entity.HasIndex(e => e.IdImpuesto, "IX_detalle_factura_id_impuesto");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_factura_id_refaccion");

            entity.HasIndex(e => e.IdServicio, "IX_detalle_factura_id_servicio");

            entity.HasIndex(e => e.IdUnidadMedida, "IX_detalle_factura_id_unidad_medida");

            entity.Property(e => e.IdDetalleFactura).HasColumnName("id_detalle_factura");
            entity.Property(e => e.Cantidad)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.ClaveProdServSat)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("clave_prod_serv_sat");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .HasColumnName("descripcion");
            entity.Property(e => e.Descuento)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("descuento");
            entity.Property(e => e.IdFactura).HasColumnName("id_factura");
            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("precio_unitario");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdFactura)
                .HasConstraintName("FK_detalle_factura_id_factura");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_factura_id_impuesto");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdRefaccion)
                .HasConstraintName("FK_detalle_factura_id_refaccion");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdServicio)
                .HasConstraintName("FK_detalle_factura_id_servicio");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdUnidadMedida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_factura_id_unidad_medida");
        });

        modelBuilder.Entity<DetalleMovimiento>(entity =>
        {
            entity.HasKey(e => e.IdDetalleMovimiento);

            entity.ToTable("detalle_movimiento");

            entity.HasIndex(e => e.IdMovimiento, "IX_detalle_movimiento_id_movimiento");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_movimiento_id_refaccion");

            entity.HasIndex(e => e.IdTarea, "IX_detalle_movimiento_id_tarea");

            entity.HasIndex(e => e.IdUbicacionDestino, "IX_detalle_movimiento_id_ubicacion_destino");

            entity.HasIndex(e => e.IdUbicacionOrigen, "IX_detalle_movimiento_id_ubicacion_origen");

            entity.Property(e => e.IdDetalleMovimiento).HasColumnName("id_detalle_movimiento");
            entity.Property(e => e.Cantidad)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdTarea).HasColumnName("id_tarea");
            entity.Property(e => e.IdUbicacionDestino).HasColumnName("id_ubicacion_destino");
            entity.Property(e => e.IdUbicacionOrigen).HasColumnName("id_ubicacion_origen");
            entity.Property(e => e.Lote)
                .HasMaxLength(30)
                .HasColumnName("lote");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.DetalleMovimientos)
                .HasForeignKey(d => d.IdMovimiento)
                .HasConstraintName("FK_detalle_movimiento_id_movimiento");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleMovimientos)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_movimiento_id_refaccion");

            entity.HasOne(d => d.IdTareaNavigation).WithMany(p => p.DetalleMovimientos)
                .HasForeignKey(d => d.IdTarea)
                .HasConstraintName("FK_detalle_movimiento_id_tarea");

            entity.HasOne(d => d.IdUbicacionDestinoNavigation).WithMany(p => p.DetalleMovimientoIdUbicacionDestinoNavigations)
                .HasForeignKey(d => d.IdUbicacionDestino)
                .HasConstraintName("FK_detalle_movimiento_id_ubicacion_destino");

            entity.HasOne(d => d.IdUbicacionOrigenNavigation).WithMany(p => p.DetalleMovimientoIdUbicacionOrigenNavigations)
                .HasForeignKey(d => d.IdUbicacionOrigen)
                .HasConstraintName("FK_detalle_movimiento_id_ubicacion_origen");
        });

        modelBuilder.Entity<DetalleOrdenCompra>(entity =>
        {
            entity.HasKey(e => e.IdDetalleOrdenCompra);

            entity.ToTable("detalle_orden_compra");

            entity.HasIndex(e => e.IdDetalleRequisicion, "IX_detalle_orden_compra_id_detalle_requisicion");

            entity.HasIndex(e => e.IdImpuesto, "IX_detalle_orden_compra_id_impuesto");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_orden_compra_id_refaccion");

            entity.HasIndex(e => new { e.IdOrdenCompra, e.IdRefaccion }, "uq_detalle_orden_compra_doc").IsUnique();

            entity.Property(e => e.IdDetalleOrdenCompra).HasColumnName("id_detalle_orden_compra");
            entity.Property(e => e.CantidadOrdenada)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_ordenada");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.DescuentoPct)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("descuento_pct");
            entity.Property(e => e.IdDetalleRequisicion).HasColumnName("id_detalle_requisicion");
            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");

            entity.HasOne(d => d.IdDetalleRequisicionNavigation).WithMany(p => p.DetalleOrdenCompras)
                .HasForeignKey(d => d.IdDetalleRequisicion)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_detalle_orden_compra_id_detalle_requisicion");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.DetalleOrdenCompras)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_orden_compra_id_impuesto");

            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.DetalleOrdenCompras)
                .HasForeignKey(d => d.IdOrdenCompra)
                .HasConstraintName("FK_detalle_orden_compra_id_orden_compra");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleOrdenCompras)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_orden_compra_id_refaccion");
        });

        modelBuilder.Entity<DetallePago>(entity =>
        {
            entity.HasKey(e => e.IdDetallePago);

            entity.ToTable("detalle_pago");

            entity.HasIndex(e => e.IdMetodoPago, "IX_detalle_pago_id_metodo_pago");

            entity.HasIndex(e => e.IdPago, "IX_detalle_pago_id_pago");

            entity.Property(e => e.IdDetallePago).HasColumnName("id_detalle_pago");
            entity.Property(e => e.Banco)
                .HasMaxLength(60)
                .HasColumnName("banco");
            entity.Property(e => e.IdMetodoPago).HasColumnName("id_metodo_pago");
            entity.Property(e => e.IdPago).HasColumnName("id_pago");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Referencia)
                .HasMaxLength(60)
                .HasColumnName("referencia");
            entity.Property(e => e.UltimosDigitosTarjeta)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ultimos_digitos_tarjeta");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.DetallePagos)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_pago_id_metodo_pago");

            entity.HasOne(d => d.IdPagoNavigation).WithMany(p => p.DetallePagos)
                .HasForeignKey(d => d.IdPago)
                .HasConstraintName("FK_detalle_pago_id_pago");
        });

        modelBuilder.Entity<DetalleRecepcionCompra>(entity =>
        {
            entity.HasKey(e => e.IdDetalleRecepcion);

            entity.ToTable("detalle_recepcion_compra");

            entity.HasIndex(e => e.IdDetalleOrdenCompra, "IX_detalle_recepcion_compra_id_detalle_orden_compra");

            entity.HasIndex(e => e.IdUbicacion, "IX_detalle_recepcion_compra_id_ubicacion");

            entity.HasIndex(e => new { e.IdRecepcionCompra, e.IdDetalleOrdenCompra }, "uq_detalle_recepcion_compra_drc").IsUnique();

            entity.Property(e => e.IdDetalleRecepcion).HasColumnName("id_detalle_recepcion");
            entity.Property(e => e.CantidadRechazada)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_rechazada");
            entity.Property(e => e.CantidadRecibida)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_recibida");
            entity.Property(e => e.FechaCaducidad).HasColumnName("fecha_caducidad");
            entity.Property(e => e.IdDetalleOrdenCompra).HasColumnName("id_detalle_orden_compra");
            entity.Property(e => e.IdRecepcionCompra).HasColumnName("id_recepcion_compra");
            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");
            entity.Property(e => e.Lote)
                .HasMaxLength(30)
                .HasColumnName("lote");

            entity.HasOne(d => d.IdDetalleOrdenCompraNavigation).WithMany(p => p.DetalleRecepcionCompras)
                .HasForeignKey(d => d.IdDetalleOrdenCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_recepcion_compra_id_detalle_orden_compra");

            entity.HasOne(d => d.IdRecepcionCompraNavigation).WithMany(p => p.DetalleRecepcionCompras)
                .HasForeignKey(d => d.IdRecepcionCompra)
                .HasConstraintName("FK_detalle_recepcion_compra_id_recepcion_compra");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.DetalleRecepcionCompras)
                .HasForeignKey(d => d.IdUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_recepcion_compra_id_ubicacion");
        });

        modelBuilder.Entity<DetalleRequisicion>(entity =>
        {
            entity.HasKey(e => e.IdDetalleRequisicion);

            entity.ToTable("detalle_requisicion");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_requisicion_id_refaccion");

            entity.HasIndex(e => new { e.IdRequisicion, e.IdRefaccion }, "uq_detalle_requisicion_drq").IsUnique();

            entity.Property(e => e.IdDetalleRequisicion).HasColumnName("id_detalle_requisicion");
            entity.Property(e => e.CantidadSolicitada)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_solicitada");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdRequisicion).HasColumnName("id_requisicion");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleRequisicions)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_requisicion_id_refaccion");

            entity.HasOne(d => d.IdRequisicionNavigation).WithMany(p => p.DetalleRequisicions)
                .HasForeignKey(d => d.IdRequisicion)
                .HasConstraintName("FK_detalle_requisicion_id_requisicion");
        });

        modelBuilder.Entity<DetalleReserva>(entity =>
        {
            entity.HasKey(e => e.IdDetalleReserva);

            entity.ToTable("detalle_reserva");

            entity.HasIndex(e => e.IdDetalleCotizacion, "IX_detalle_reserva_id_detalle_cotizacion");

            entity.HasIndex(e => e.IdRefaccion, "IX_detalle_reserva_id_refaccion");

            entity.HasIndex(e => new { e.IdReserva, e.IdRefaccion }, "uq_detalle_reserva_dr").IsUnique();

            entity.Property(e => e.IdDetalleReserva).HasColumnName("id_detalle_reserva");
            entity.Property(e => e.CantidadReservada)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_reservada");
            entity.Property(e => e.CantidadSurtida)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_surtida");
            entity.Property(e => e.IdDetalleCotizacion).HasColumnName("id_detalle_cotizacion");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");

            entity.HasOne(d => d.IdDetalleCotizacionNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.IdDetalleCotizacion)
                .HasConstraintName("FK_detalle_reserva_id_detalle_cotizacion");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_reserva_id_refaccion");

            entity.HasOne(d => d.IdReservaNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.IdReserva)
                .HasConstraintName("FK_detalle_reserva_id_reserva");
        });

        modelBuilder.Entity<DevolucionesProveedor>(entity =>
        {
            entity.HasKey(e => e.IdDevolucionProveedor);

            entity.ToTable("devoluciones_proveedor");

            entity.HasIndex(e => e.IdDetalleRecepcion, "IX_devoluciones_proveedor_id_detalle_recepcion");

            entity.HasIndex(e => e.IdEmpleadoRegistra, "IX_devoluciones_proveedor_id_empleado_registra");

            entity.Property(e => e.IdDevolucionProveedor).HasColumnName("id_devolucion_proveedor");
            entity.Property(e => e.CantidadDevuelta)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_devuelta");
            entity.Property(e => e.Estatus)
                .HasMaxLength(20)
                .HasDefaultValue("solicitada")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaDevolucion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_devolucion");
            entity.Property(e => e.FolioNotaCredito)
                .HasMaxLength(30)
                .HasColumnName("folio_nota_credito");
            entity.Property(e => e.IdDetalleRecepcion).HasColumnName("id_detalle_recepcion");
            entity.Property(e => e.IdEmpleadoRegistra).HasColumnName("id_empleado_registra");
            entity.Property(e => e.MontoCredito)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("monto_credito");
            entity.Property(e => e.Motivo)
                .HasMaxLength(20)
                .HasColumnName("motivo");

            entity.HasOne(d => d.IdDetalleRecepcionNavigation).WithMany(p => p.DevolucionesProveedors)
                .HasForeignKey(d => d.IdDetalleRecepcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_devoluciones_proveedor_id_detalle_recepcion");

            entity.HasOne(d => d.IdEmpleadoRegistraNavigation).WithMany(p => p.DevolucionesProveedors)
                .HasForeignKey(d => d.IdEmpleadoRegistra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_devoluciones_proveedor_id_empleado_registra");
        });

        modelBuilder.Entity<Diagnostico>(entity =>
        {
            entity.HasKey(e => e.IdDiagnostico);

            entity.ToTable("diagnosticos");

            entity.HasIndex(e => e.IdEmpleadoTecnico, "IX_diagnosticos_id_empleado_tecnico");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_diagnosticos_id_orden_trabajo");

            entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
            entity.Property(e => e.Conclusion).HasColumnName("conclusion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("en_proceso")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaHoraFin)
                .HasPrecision(0)
                .HasColumnName("fecha_hora_fin");
            entity.Property(e => e.FechaHoraInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_hora_inicio");
            entity.Property(e => e.IdEmpleadoTecnico).HasColumnName("id_empleado_tecnico");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.RequiereReparacion)
                .HasDefaultValue(true)
                .HasColumnName("requiere_reparacion");
            entity.Property(e => e.SintomaConfirmado)
                .HasMaxLength(500)
                .HasColumnName("sintoma_confirmado");

            entity.HasOne(d => d.IdEmpleadoTecnicoNavigation).WithMany(p => p.Diagnosticos)
                .HasForeignKey(d => d.IdEmpleadoTecnico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_diagnosticos_id_empleado_tecnico");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Diagnosticos)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_diagnosticos_id_orden_trabajo");
        });

        modelBuilder.Entity<DiagnosticoFalla>(entity =>
        {
            entity.HasKey(e => e.IdDiagnosticoFalla);

            entity.ToTable("diagnostico_fallas");

            entity.HasIndex(e => e.IdFalla, "IX_diagnostico_fallas_id_falla");

            entity.HasIndex(e => e.IdResultadoPrueba, "IX_diagnostico_fallas_id_resultado_prueba");

            entity.HasIndex(e => new { e.IdDiagnostico, e.IdFalla }, "uq_diagnostico_fallas_df").IsUnique();

            entity.Property(e => e.IdDiagnosticoFalla).HasColumnName("id_diagnostico_falla");
            entity.Property(e => e.CausaProbable)
                .HasMaxLength(300)
                .HasColumnName("causa_probable");
            entity.Property(e => e.Confirmada).HasColumnName("confirmada");
            entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
            entity.Property(e => e.IdFalla).HasColumnName("id_falla");
            entity.Property(e => e.IdResultadoPrueba).HasColumnName("id_resultado_prueba");
            entity.Property(e => e.PrioridadReparacion).HasColumnName("prioridad_reparacion");

            entity.HasOne(d => d.IdDiagnosticoNavigation).WithMany(p => p.DiagnosticoFallas)
                .HasForeignKey(d => d.IdDiagnostico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_diagnostico_fallas_id_diagnostico");

            entity.HasOne(d => d.IdFallaNavigation).WithMany(p => p.DiagnosticoFallas)
                .HasForeignKey(d => d.IdFalla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_diagnostico_fallas_id_falla");

            entity.HasOne(d => d.IdResultadoPruebaNavigation).WithMany(p => p.DiagnosticoFallas)
                .HasForeignKey(d => d.IdResultadoPrueba)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_diagnostico_fallas_id_resultado_prueba");
        });

        modelBuilder.Entity<DiagnosticoPrueba>(entity =>
        {
            entity.HasKey(e => e.IdPruebaDiagnostico);

            entity.ToTable("diagnostico_pruebas");

            entity.HasIndex(e => e.CodigoPrueba, "uq_diagnostico_pruebas_codigo_prueba").IsUnique();

            entity.Property(e => e.IdPruebaDiagnostico).HasColumnName("id_prueba_diagnostico");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CodigoPrueba)
                .HasMaxLength(20)
                .HasColumnName("codigo_prueba");
            entity.Property(e => e.DuracionEstimadaMin).HasColumnName("duracion_estimada_min");
            entity.Property(e => e.EquipoRequerido)
                .HasMaxLength(80)
                .HasColumnName("equipo_requerido");
            entity.Property(e => e.NombrePrueba)
                .HasMaxLength(100)
                .HasColumnName("nombre_prueba");
            entity.Property(e => e.Procedimiento).HasColumnName("procedimiento");
            entity.Property(e => e.SistemaVehicular)
                .HasMaxLength(20)
                .HasColumnName("sistema_vehicular");
        });

        modelBuilder.Entity<DireccionesCliente>(entity =>
        {
            entity.HasKey(e => e.IdDireccionCliente);

            entity.ToTable("direcciones_cliente");

            entity.HasIndex(e => e.IdCliente, "IX_direcciones_cliente_id_cliente");

            entity.Property(e => e.IdDireccionCliente).HasColumnName("id_direccion_cliente");
            entity.Property(e => e.Calle)
                .HasMaxLength(100)
                .HasColumnName("calle");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_postal");
            entity.Property(e => e.Colonia)
                .HasMaxLength(80)
                .HasColumnName("colonia");
            entity.Property(e => e.EsPrincipal).HasColumnName("es_principal");
            entity.Property(e => e.Estado)
                .HasMaxLength(60)
                .HasColumnName("estado");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.Municipio)
                .HasMaxLength(80)
                .HasColumnName("municipio");
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(10)
                .HasColumnName("numero_exterior");
            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(10)
                .HasColumnName("numero_interior");
            entity.Property(e => e.TipoDireccion)
                .HasMaxLength(15)
                .HasColumnName("tipo_direccion");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.DireccionesClientes)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK_direcciones_cliente_id_cliente");
        });

        modelBuilder.Entity<DocumentosVehiculo>(entity =>
        {
            entity.HasKey(e => e.IdDocumentoVehiculo);

            entity.ToTable("documentos_vehiculo");

            entity.HasIndex(e => e.IdUsuarioRegistro, "IX_documentos_vehiculo_id_usuario_registro");

            entity.HasIndex(e => e.IdVehiculo, "IX_documentos_vehiculo_id_vehiculo");

            entity.Property(e => e.IdDocumentoVehiculo).HasColumnName("id_documento_vehiculo");
            entity.Property(e => e.ArchivoUrl)
                .HasMaxLength(300)
                .HasColumnName("archivo_url");
            entity.Property(e => e.FechaEmision).HasColumnName("fecha_emision");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.IdUsuarioRegistro).HasColumnName("id_usuario_registro");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(40)
                .HasColumnName("numero_documento");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(30)
                .HasColumnName("tipo_documento");

            entity.HasOne(d => d.IdUsuarioRegistroNavigation).WithMany(p => p.DocumentosVehiculos)
                .HasForeignKey(d => d.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_documentos_vehiculo_id_usuario_registro");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.DocumentosVehiculos)
                .HasForeignKey(d => d.IdVehiculo)
                .HasConstraintName("FK_documentos_vehiculo_id_vehiculo");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado);

            entity.ToTable("empleados");

            entity.HasIndex(e => e.IdEmpleadoJefe, "IX_empleados_id_empleado_jefe");

            entity.HasIndex(e => e.IdPuesto, "IX_empleados_id_puesto");

            entity.HasIndex(e => e.CorreoInstitucional, "uq_empleados_correo_institucional")
                .IsUnique()
                .HasFilter("([correo_institucional] IS NOT NULL)");

            entity.HasIndex(e => e.Curp, "uq_empleados_curp").IsUnique();

            entity.HasIndex(e => e.Nss, "uq_empleados_nss").IsUnique();

            entity.HasIndex(e => e.NumeroEmpleado, "uq_empleados_numero_empleado").IsUnique();

            entity.HasIndex(e => e.Rfc, "uq_empleados_rfc").IsUnique();

            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.CorreoInstitucional)
                .HasMaxLength(150)
                .HasColumnName("correo_institucional");
            entity.Property(e => e.Curp)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("curp");
            entity.Property(e => e.Estatus)
                .HasMaxLength(10)
                .HasDefaultValue("activo")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaBaja).HasColumnName("fecha_baja");
            entity.Property(e => e.FechaIngreso).HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdEmpleadoJefe).HasColumnName("id_empleado_jefe");
            entity.Property(e => e.IdPuesto).HasColumnName("id_puesto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(60)
                .HasColumnName("nombre");
            entity.Property(e => e.Nss)
                .HasMaxLength(11)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nss");
            entity.Property(e => e.NumeroEmpleado)
                .HasMaxLength(15)
                .HasColumnName("numero_empleado");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfc");
            entity.Property(e => e.SalarioDiario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_diario");
            entity.Property(e => e.TelefonoMovil)
                .HasMaxLength(15)
                .HasColumnName("telefono_movil");

            entity.HasOne(d => d.IdEmpleadoJefeNavigation).WithMany(p => p.InverseIdEmpleadoJefeNavigation)
                .HasForeignKey(d => d.IdEmpleadoJefe)
                .HasConstraintName("FK_empleados_id_empleado_jefe");

            entity.HasOne(d => d.IdPuestoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdPuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_empleados_id_puesto");
        });

        modelBuilder.Entity<EmpleadoEspecialidad>(entity =>
        {
            entity.HasKey(e => new { e.IdEmpleado, e.IdEspecialidad });

            entity.ToTable("empleado_especialidad");

            entity.HasIndex(e => e.IdEspecialidad, "IX_empleado_especialidad_id_especialidad");

            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdEspecialidad).HasColumnName("id_especialidad");
            entity.Property(e => e.AniosExperiencia).HasColumnName("anios_experiencia");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.NivelDominio)
                .HasMaxLength(15)
                .HasColumnName("nivel_dominio");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.EmpleadoEspecialidads)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK_empleado_especialidad_id_empleado");

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.EmpleadoEspecialidads)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_empleado_especialidad_id_especialidad");
        });

        modelBuilder.Entity<EncuestasSatisfaccion>(entity =>
        {
            entity.HasKey(e => e.IdEncuesta);

            entity.ToTable("encuestas_satisfaccion");

            entity.HasIndex(e => e.IdCliente, "IX_encuestas_satisfaccion_id_cliente");

            entity.HasIndex(e => e.IdOrdenTrabajo, "uq_encuestas_satisfaccion_id_orden_trabajo").IsUnique();

            entity.Property(e => e.IdEncuesta).HasColumnName("id_encuesta");
            entity.Property(e => e.CalificacionAtencion).HasColumnName("calificacion_atencion");
            entity.Property(e => e.CalificacionCalidad).HasColumnName("calificacion_calidad");
            entity.Property(e => e.CalificacionGeneral).HasColumnName("calificacion_general");
            entity.Property(e => e.CalificacionTiempo).HasColumnName("calificacion_tiempo");
            entity.Property(e => e.Comentarios)
                .HasMaxLength(1000)
                .HasColumnName("comentarios");
            entity.Property(e => e.FechaEnvio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_envio");
            entity.Property(e => e.FechaRespuesta)
                .HasPrecision(0)
                .HasColumnName("fecha_respuesta");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.EncuestasSatisfaccions)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_encuestas_satisfaccion_id_cliente");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithOne(p => p.EncuestasSatisfaccion)
                .HasForeignKey<EncuestasSatisfaccion>(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_encuestas_satisfaccion_id_orden_trabajo");
        });

        modelBuilder.Entity<Especialidade>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad);

            entity.ToTable("especialidades");

            entity.HasIndex(e => e.NombreEspecialidad, "uq_especialidades_nombre_especialidad").IsUnique();

            entity.Property(e => e.IdEspecialidad).HasColumnName("id_especialidad");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreEspecialidad)
                .HasMaxLength(60)
                .HasColumnName("nombre_especialidad");
            entity.Property(e => e.SistemaVehicular)
                .HasMaxLength(30)
                .HasColumnName("sistema_vehicular");
        });

        modelBuilder.Entity<EstadosOrden>(entity =>
        {
            entity.HasKey(e => e.IdEstadoOrden);

            entity.ToTable("estados_orden");

            entity.HasIndex(e => e.ClaveEstado, "uq_estados_orden_clave_estado").IsUnique();

            entity.Property(e => e.IdEstadoOrden).HasColumnName("id_estado_orden");
            entity.Property(e => e.ClaveEstado)
                .HasMaxLength(20)
                .HasColumnName("clave_estado");
            entity.Property(e => e.ColorHex)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color_hex");
            entity.Property(e => e.EsFinal).HasColumnName("es_final");
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(40)
                .HasColumnName("nombre_estado");
            entity.Property(e => e.OrdenFlujo).HasColumnName("orden_flujo");
        });

        modelBuilder.Entity<Evidencia>(entity =>
        {
            entity.HasKey(e => e.IdEvidencia);

            entity.ToTable("evidencias");

            entity.HasIndex(e => e.IdInspeccionResultado, "IX_evidencias_id_inspeccion_resultado");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_evidencias_id_orden_trabajo");

            entity.HasIndex(e => e.IdRecepcion, "IX_evidencias_id_recepcion");

            entity.HasIndex(e => e.IdUsuarioCaptura, "IX_evidencias_id_usuario_captura");

            entity.Property(e => e.IdEvidencia).HasColumnName("id_evidencia");
            entity.Property(e => e.ArchivoUrl)
                .HasMaxLength(300)
                .HasColumnName("archivo_url");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaCaptura)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_captura");
            entity.Property(e => e.HashSha256)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("hash_sha256");
            entity.Property(e => e.IdInspeccionResultado).HasColumnName("id_inspeccion_resultado");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.IdUsuarioCaptura).HasColumnName("id_usuario_captura");
            entity.Property(e => e.TipoArchivo)
                .HasMaxLength(10)
                .HasColumnName("tipo_archivo");

            entity.HasOne(d => d.IdInspeccionResultadoNavigation).WithMany(p => p.Evidencia)
                .HasForeignKey(d => d.IdInspeccionResultado)
                .HasConstraintName("FK_evidencias_id_inspeccion_resultado");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Evidencia)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK_evidencias_id_orden_trabajo");

            entity.HasOne(d => d.IdRecepcionNavigation).WithMany(p => p.Evidencia)
                .HasForeignKey(d => d.IdRecepcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_evidencias_id_recepcion");

            entity.HasOne(d => d.IdUsuarioCapturaNavigation).WithMany(p => p.Evidencia)
                .HasForeignKey(d => d.IdUsuarioCaptura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_evidencias_id_usuario_captura");
        });

        modelBuilder.Entity<Existencia>(entity =>
        {
            entity.HasKey(e => e.IdExistencia);

            entity.ToTable("existencias");

            entity.HasIndex(e => e.IdUbicacion, "IX_existencias_id_ubicacion");

            entity.HasIndex(e => new { e.IdRefaccion, e.IdUbicacion }, "uq_existencias_ex").IsUnique();

            entity.Property(e => e.IdExistencia).HasColumnName("id_existencia");
            entity.Property(e => e.CantidadDisponible)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_disponible");
            entity.Property(e => e.CantidadReservada)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("cantidad_reservada");
            entity.Property(e => e.FechaUltimoMovimiento)
                .HasPrecision(0)
                .HasColumnName("fecha_ultimo_movimiento");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.Existencia)
                .HasForeignKey(d => d.IdRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_existencias_id_refaccion");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.Existencia)
                .HasForeignKey(d => d.IdUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_existencias_id_ubicacion");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura);

            entity.ToTable("facturas");

            entity.HasIndex(e => e.IdCliente, "IX_facturas_id_cliente");

            entity.HasIndex(e => e.IdEmpleadoEmite, "IX_facturas_id_empleado_emite");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_facturas_id_orden_trabajo");

            entity.HasIndex(e => new { e.Serie, e.Folio }, "uq_facturas_sf").IsUnique();

            entity.HasIndex(e => e.UuidCfdi, "uq_facturas_uuid_cfdi")
                .IsUnique()
                .HasFilter("([uuid_cfdi] IS NOT NULL)");

            entity.Property(e => e.IdFactura).HasColumnName("id_factura");
            entity.Property(e => e.Descuento)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("descuento");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("borrador")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaEmision)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_emision");
            entity.Property(e => e.FechaTimbrado)
                .HasPrecision(0)
                .HasColumnName("fecha_timbrado");
            entity.Property(e => e.Folio).HasColumnName("folio");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdEmpleadoEmite).HasColumnName("id_empleado_emite");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.ImpuestosTrasladados)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("impuestos_trasladados");
            entity.Property(e => e.MetodoPagoSat)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("metodo_pago_sat");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("MXN")
                .IsFixedLength()
                .HasColumnName("moneda");
            entity.Property(e => e.Serie)
                .HasMaxLength(10)
                .HasColumnName("serie");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("subtotal");
            entity.Property(e => e.TipoCambio)
                .HasColumnType("decimal(10, 4)")
                .HasColumnName("tipo_cambio");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("total");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("uso_cfdi");
            entity.Property(e => e.UuidCfdi)
                .HasMaxLength(36)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("uuid_cfdi");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_facturas_id_cliente");

            entity.HasOne(d => d.IdEmpleadoEmiteNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdEmpleadoEmite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_facturas_id_empleado_emite");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_facturas_id_orden_trabajo");
        });

        modelBuilder.Entity<FacturasProveedor>(entity =>
        {
            entity.HasKey(e => e.IdFacturaProveedor);

            entity.ToTable("facturas_proveedor");

            entity.HasIndex(e => e.IdOrdenCompra, "IX_facturas_proveedor_id_orden_compra");

            entity.HasIndex(e => e.IdProveedor, "IX_facturas_proveedor_id_proveedor");

            entity.HasIndex(e => e.UuidCfdi, "uq_facturas_proveedor_uuid_cfdi").IsUnique();

            entity.Property(e => e.IdFacturaProveedor).HasColumnName("id_factura_proveedor");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("registrada")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaEmision).HasColumnName("fecha_emision");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.Impuestos)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("impuestos");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("MXN")
                .IsFixedLength()
                .HasColumnName("moneda");
            entity.Property(e => e.SerieFolio)
                .HasMaxLength(30)
                .HasColumnName("serie_folio");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("total");
            entity.Property(e => e.UuidCfdi)
                .HasMaxLength(36)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("uuid_cfdi");

            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.FacturasProveedors)
                .HasForeignKey(d => d.IdOrdenCompra)
                .HasConstraintName("FK_facturas_proveedor_id_orden_compra");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.FacturasProveedors)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_facturas_proveedor_id_proveedor");
        });

        modelBuilder.Entity<FirmasAutorizacion>(entity =>
        {
            entity.HasKey(e => e.IdFirmaAutorizacion);

            entity.ToTable("firmas_autorizacion");

            entity.HasIndex(e => e.IdAutorizacionCliente, "IX_firmas_autorizacion_id_autorizacion_cliente");

            entity.Property(e => e.IdFirmaAutorizacion).HasColumnName("id_firma_autorizacion");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("direccion_ip");
            entity.Property(e => e.FechaFirma)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_firma");
            entity.Property(e => e.FirmaImagen).HasColumnName("firma_imagen");
            entity.Property(e => e.HashDocumento)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("hash_documento");
            entity.Property(e => e.IdAutorizacionCliente).HasColumnName("id_autorizacion_cliente");
            entity.Property(e => e.NombreFirmante)
                .HasMaxLength(100)
                .HasColumnName("nombre_firmante");
            entity.Property(e => e.TipoFirma)
                .HasMaxLength(20)
                .HasColumnName("tipo_firma");

            entity.HasOne(d => d.IdAutorizacionClienteNavigation).WithMany(p => p.FirmasAutorizacions)
                .HasForeignKey(d => d.IdAutorizacionCliente)
                .HasConstraintName("FK_firmas_autorizacion_id_autorizacion_cliente");
        });

        modelBuilder.Entity<Garantia>(entity =>
        {
            entity.HasKey(e => e.IdGarantia);

            entity.ToTable("garantias");

            entity.HasIndex(e => e.IdOrdenServicio, "IX_garantias_id_orden_servicio");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_garantias_id_orden_trabajo");

            entity.HasIndex(e => e.IdRefaccion, "IX_garantias_id_refaccion");

            entity.HasIndex(e => e.FolioGarantia, "uq_garantias_folio_garantia").IsUnique();

            entity.Property(e => e.IdGarantia).HasColumnName("id_garantia");
            entity.Property(e => e.Condiciones)
                .HasMaxLength(500)
                .HasColumnName("condiciones");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("vigente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.FolioGarantia)
                .HasMaxLength(20)
                .HasColumnName("folio_garantia");
            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.KilometrajeLimite).HasColumnName("kilometraje_limite");
            entity.Property(e => e.TipoGarantia)
                .HasMaxLength(15)
                .HasColumnName("tipo_garantia");

            entity.HasOne(d => d.IdOrdenServicioNavigation).WithMany(p => p.Garantia)
                .HasForeignKey(d => d.IdOrdenServicio)
                .HasConstraintName("FK_garantias_id_orden_servicio");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Garantia)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_garantias_id_orden_trabajo");

            entity.HasOne(d => d.IdRefaccionNavigation).WithMany(p => p.Garantia)
                .HasForeignKey(d => d.IdRefaccion)
                .HasConstraintName("FK_garantias_id_refaccion");
        });

        modelBuilder.Entity<HistorialEstadoOrden>(entity =>
        {
            entity.HasKey(e => e.IdHistorialEstado);

            entity.ToTable("historial_estado_orden");

            entity.HasIndex(e => e.IdEstadoAnterior, "IX_historial_estado_orden_id_estado_anterior");

            entity.HasIndex(e => e.IdEstadoNuevo, "IX_historial_estado_orden_id_estado_nuevo");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_historial_estado_orden_id_orden_trabajo");

            entity.HasIndex(e => e.IdUsuario, "IX_historial_estado_orden_id_usuario");

            entity.Property(e => e.IdHistorialEstado).HasColumnName("id_historial_estado");
            entity.Property(e => e.Comentario)
                .HasMaxLength(250)
                .HasColumnName("comentario");
            entity.Property(e => e.FechaCambio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_cambio");
            entity.Property(e => e.IdEstadoAnterior).HasColumnName("id_estado_anterior");
            entity.Property(e => e.IdEstadoNuevo).HasColumnName("id_estado_nuevo");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdEstadoAnteriorNavigation).WithMany(p => p.HistorialEstadoOrdenIdEstadoAnteriorNavigations)
                .HasForeignKey(d => d.IdEstadoAnterior)
                .HasConstraintName("FK_historial_estado_orden_id_estado_anterior");

            entity.HasOne(d => d.IdEstadoNuevoNavigation).WithMany(p => p.HistorialEstadoOrdenIdEstadoNuevoNavigations)
                .HasForeignKey(d => d.IdEstadoNuevo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_estado_orden_id_estado_nuevo");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.HistorialEstadoOrdens)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_estado_orden_id_orden_trabajo");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialEstadoOrdens)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_estado_orden_id_usuario");
        });

        modelBuilder.Entity<HistorialKilometraje>(entity =>
        {
            entity.HasKey(e => e.IdHistorialKm);

            entity.ToTable("historial_kilometraje");

            entity.HasIndex(e => e.IdRecepcion, "IX_historial_kilometraje_id_recepcion");

            entity.HasIndex(e => e.IdVehiculo, "IX_historial_kilometraje_id_vehiculo");

            entity.HasIndex(e => new { e.IdVehiculo, e.FechaLectura }, "IX_historial_km_vehiculo_fecha");

            entity.Property(e => e.IdHistorialKm).HasColumnName("id_historial_km");
            entity.Property(e => e.FechaLectura)
                .HasPrecision(0)
                .HasColumnName("fecha_lectura");
            entity.Property(e => e.Fuente)
                .HasMaxLength(15)
                .HasColumnName("fuente");
            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.Kilometraje).HasColumnName("kilometraje");

            entity.HasOne(d => d.IdRecepcionNavigation).WithMany(p => p.HistorialKilometrajes)
                .HasForeignKey(d => d.IdRecepcion)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_historial_kilometraje_id_recepcion");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.HistorialKilometrajes)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_kilometraje_id_vehiculo");
        });

        modelBuilder.Entity<HistorialPropietario>(entity =>
        {
            entity.HasKey(e => e.IdHistorialPropietario);

            entity.ToTable("historial_propietarios");

            entity.HasIndex(e => e.IdCliente, "IX_historial_propietarios_id_cliente");

            entity.HasIndex(e => e.IdVehiculo, "UQ_historial_propietarios_vigente")
                .IsUnique()
                .HasFilter("([fecha_fin] IS NULL)");

            entity.HasIndex(e => new { e.IdVehiculo, e.FechaInicio }, "uq_historial_propietarios_prop").IsUnique();

            entity.Property(e => e.IdHistorialPropietario).HasColumnName("id_historial_propietario");
            entity.Property(e => e.DocumentoAcreditacion)
                .HasMaxLength(60)
                .HasColumnName("documento_acreditacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.MotivoCambio)
                .HasMaxLength(20)
                .HasColumnName("motivo_cambio");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.HistorialPropietarios)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_propietarios_id_cliente");

            entity.HasOne(d => d.IdVehiculoNavigation).WithOne(p => p.HistorialPropietario)
                .HasForeignKey<HistorialPropietario>(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_propietarios_id_vehiculo");
        });

        modelBuilder.Entity<HistorialReparacion>(entity =>
        {
            entity.HasKey(e => e.IdHistorialReparacion);

            entity.ToTable("historial_reparacion");

            entity.HasIndex(e => e.IdOperacion, "IX_historial_reparacion_id_operacion");

            entity.HasIndex(e => e.IdOrdenServicio, "IX_historial_reparacion_id_orden_servicio");

            entity.HasIndex(e => e.IdUsuario, "IX_historial_reparacion_id_usuario");

            entity.Property(e => e.IdHistorialReparacion).HasColumnName("id_historial_reparacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaEvento)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_evento");
            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.TipoEvento)
                .HasMaxLength(20)
                .HasColumnName("tipo_evento");

            entity.HasOne(d => d.IdOperacionNavigation).WithMany(p => p.HistorialReparacions)
                .HasForeignKey(d => d.IdOperacion)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_historial_reparacion_id_operacion");

            entity.HasOne(d => d.IdOrdenServicioNavigation).WithMany(p => p.HistorialReparacions)
                .HasForeignKey(d => d.IdOrdenServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_reparacion_id_orden_servicio");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialReparacions)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_reparacion_id_usuario");
        });

        modelBuilder.Entity<HorariosEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdHorarioEmpleado);

            entity.ToTable("horarios_empleado");

            entity.HasIndex(e => e.IdTurno, "IX_horarios_empleado_id_turno");

            entity.HasIndex(e => new { e.IdEmpleado, e.DiaSemana, e.FechaInicioVigencia }, "uq_horarios_empleado_horario").IsUnique();

            entity.Property(e => e.IdHorarioEmpleado).HasColumnName("id_horario_empleado");
            entity.Property(e => e.DiaSemana).HasColumnName("dia_semana");
            entity.Property(e => e.FechaFinVigencia).HasColumnName("fecha_fin_vigencia");
            entity.Property(e => e.FechaInicioVigencia).HasColumnName("fecha_inicio_vigencia");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTurno).HasColumnName("id_turno");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.HorariosEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_horarios_empleado_id_empleado");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.HorariosEmpleados)
                .HasForeignKey(d => d.IdTurno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_horarios_empleado_id_turno");
        });

        modelBuilder.Entity<Impuesto>(entity =>
        {
            entity.HasKey(e => e.IdImpuesto);

            entity.ToTable("impuestos");

            entity.HasIndex(e => e.NombreImpuesto, "uq_impuestos_nombre_impuesto").IsUnique();

            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.AplicaA)
                .HasMaxLength(15)
                .HasColumnName("aplica_a");
            entity.Property(e => e.ClaveSat)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("clave_sat");
            entity.Property(e => e.NombreImpuesto)
                .HasMaxLength(30)
                .HasColumnName("nombre_impuesto");
            entity.Property(e => e.Tasa)
                .HasColumnType("decimal(6, 4)")
                .HasColumnName("tasa");
            entity.Property(e => e.TipoFactor)
                .HasMaxLength(10)
                .HasColumnName("tipo_factor");
            entity.Property(e => e.VigenteDesde).HasColumnName("vigente_desde");
        });

        modelBuilder.Entity<InspeccionItem>(entity =>
        {
            entity.HasKey(e => e.IdInspeccionItem);

            entity.ToTable("inspeccion_items");

            entity.HasIndex(e => e.ClaveItem, "uq_inspeccion_items_clave_item").IsUnique();

            entity.Property(e => e.IdInspeccionItem).HasColumnName("id_inspeccion_item");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Categoria)
                .HasMaxLength(20)
                .HasColumnName("categoria");
            entity.Property(e => e.ClaveItem)
                .HasMaxLength(20)
                .HasColumnName("clave_item");
            entity.Property(e => e.EsObligatorio)
                .HasDefaultValue(true)
                .HasColumnName("es_obligatorio");
            entity.Property(e => e.NombreItem)
                .HasMaxLength(100)
                .HasColumnName("nombre_item");
            entity.Property(e => e.OrdenPresentacion).HasColumnName("orden_presentacion");
        });

        modelBuilder.Entity<InspeccionResultado>(entity =>
        {
            entity.HasKey(e => e.IdInspeccionResultado);

            entity.ToTable("inspeccion_resultados");

            entity.HasIndex(e => e.IdInspeccionItem, "IX_inspeccion_resultados_id_inspeccion_item");

            entity.HasIndex(e => new { e.IdInspeccion, e.IdInspeccionItem }, "uq_inspeccion_resultados_insp").IsUnique();

            entity.Property(e => e.IdInspeccionResultado).HasColumnName("id_inspeccion_resultado");
            entity.Property(e => e.Condicion)
                .HasMaxLength(15)
                .HasColumnName("condicion");
            entity.Property(e => e.IdInspeccion).HasColumnName("id_inspeccion");
            entity.Property(e => e.IdInspeccionItem).HasColumnName("id_inspeccion_item");
            entity.Property(e => e.Observacion)
                .HasMaxLength(250)
                .HasColumnName("observacion");
            entity.Property(e => e.RequiereAtencion).HasColumnName("requiere_atencion");

            entity.HasOne(d => d.IdInspeccionNavigation).WithMany(p => p.InspeccionResultados)
                .HasForeignKey(d => d.IdInspeccion)
                .HasConstraintName("FK_inspeccion_resultados_id_inspeccion");

            entity.HasOne(d => d.IdInspeccionItemNavigation).WithMany(p => p.InspeccionResultados)
                .HasForeignKey(d => d.IdInspeccionItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_inspeccion_resultados_id_inspeccion_item");
        });

        modelBuilder.Entity<Inspeccione>(entity =>
        {
            entity.HasKey(e => e.IdInspeccion);

            entity.ToTable("inspecciones");

            entity.HasIndex(e => e.IdEmpleadoInspector, "IX_inspecciones_id_empleado_inspector");

            entity.HasIndex(e => e.IdRecepcion, "IX_inspecciones_id_recepcion");

            entity.Property(e => e.IdInspeccion).HasColumnName("id_inspeccion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("en_proceso")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaHoraFin)
                .HasPrecision(0)
                .HasColumnName("fecha_hora_fin");
            entity.Property(e => e.FechaHoraInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_hora_inicio");
            entity.Property(e => e.IdEmpleadoInspector).HasColumnName("id_empleado_inspector");
            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.ObservacionesGenerales)
                .HasMaxLength(500)
                .HasColumnName("observaciones_generales");

            entity.HasOne(d => d.IdEmpleadoInspectorNavigation).WithMany(p => p.Inspecciones)
                .HasForeignKey(d => d.IdEmpleadoInspector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_inspecciones_id_empleado_inspector");

            entity.HasOne(d => d.IdRecepcionNavigation).WithMany(p => p.Inspecciones)
                .HasForeignKey(d => d.IdRecepcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_inspecciones_id_recepcion");
        });

        modelBuilder.Entity<IntentosAcceso>(entity =>
        {
            entity.HasKey(e => e.IdIntento);

            entity.ToTable("intentos_acceso");

            entity.HasIndex(e => e.IdUsuario, "IX_intentos_acceso_id_usuario");

            entity.Property(e => e.IdIntento).HasColumnName("id_intento");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("direccion_ip");
            entity.Property(e => e.FechaIntento)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_intento");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.NombreUsuarioIntentado)
                .HasMaxLength(50)
                .HasColumnName("nombre_usuario_intentado");
            entity.Property(e => e.Resultado)
                .HasMaxLength(25)
                .HasColumnName("resultado");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.IntentosAccesos)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_intentos_acceso_id_usuario");
        });

        modelBuilder.Entity<MantenimientosProgramado>(entity =>
        {
            entity.HasKey(e => e.IdMantenimiento);

            entity.ToTable("mantenimientos_programados");

            entity.HasIndex(e => e.IdCita, "IX_mantenimientos_programados_id_cita");

            entity.HasIndex(e => e.IdOrdenServicio, "IX_mantenimientos_programados_id_orden_servicio");

            entity.HasIndex(e => e.IdServicio, "IX_mantenimientos_programados_id_servicio");

            entity.HasIndex(e => e.IdVehiculo, "IX_mantenimientos_programados_id_vehiculo");

            entity.Property(e => e.IdMantenimiento).HasColumnName("id_mantenimiento");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaGeneracion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_generacion");
            entity.Property(e => e.FechaProgramada).HasColumnName("fecha_programada");
            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.KilometrajeProgramado).HasColumnName("kilometraje_programado");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.MantenimientosProgramados)
                .HasForeignKey(d => d.IdCita)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_mantenimientos_programados_id_cita");

            entity.HasOne(d => d.IdOrdenServicioNavigation).WithMany(p => p.MantenimientosProgramados)
                .HasForeignKey(d => d.IdOrdenServicio)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_mantenimientos_programados_id_orden_servicio");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.MantenimientosProgramados)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_mantenimientos_programados_id_servicio");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.MantenimientosProgramados)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_mantenimientos_programados_id_vehiculo");
        });

        modelBuilder.Entity<MarcasVehiculo>(entity =>
        {
            entity.HasKey(e => e.IdMarca);

            entity.ToTable("marcas_vehiculo");

            entity.HasIndex(e => e.NombreMarca, "uq_marcas_vehiculo_nombre_marca").IsUnique();

            entity.Property(e => e.IdMarca).HasColumnName("id_marca");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.NombreMarca)
                .HasMaxLength(40)
                .HasColumnName("nombre_marca");
            entity.Property(e => e.PaisOrigen)
                .HasMaxLength(40)
                .HasColumnName("pais_origen");
        });

        modelBuilder.Entity<MetodosPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago);

            entity.ToTable("metodos_pago");

            entity.HasIndex(e => e.ClaveMetodo, "uq_metodos_pago_clave_metodo").IsUnique();

            entity.Property(e => e.IdMetodoPago).HasColumnName("id_metodo_pago");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.AfectaEfectivoCaja).HasColumnName("afecta_efectivo_caja");
            entity.Property(e => e.ClaveMetodo)
                .HasMaxLength(10)
                .HasColumnName("clave_metodo");
            entity.Property(e => e.ClaveSatFormaPago)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("clave_sat_forma_pago");
            entity.Property(e => e.NombreMetodo)
                .HasMaxLength(40)
                .HasColumnName("nombre_metodo");
            entity.Property(e => e.RequiereReferencia).HasColumnName("requiere_referencia");
        });

        modelBuilder.Entity<ModelosVehiculo>(entity =>
        {
            entity.HasKey(e => e.IdModelo);

            entity.ToTable("modelos_vehiculo");

            entity.HasIndex(e => e.IdTipoVehiculo, "IX_modelos_vehiculo_id_tipo_vehiculo");

            entity.HasIndex(e => new { e.IdMarca, e.NombreModelo, e.AnioInicio }, "uq_modelos_vehiculo_mod").IsUnique();

            entity.Property(e => e.IdModelo).HasColumnName("id_modelo");
            entity.Property(e => e.AnioFin).HasColumnName("anio_fin");
            entity.Property(e => e.AnioInicio).HasColumnName("anio_inicio");
            entity.Property(e => e.CilindradaCc).HasColumnName("cilindrada_cc");
            entity.Property(e => e.IdMarca).HasColumnName("id_marca");
            entity.Property(e => e.IdTipoVehiculo).HasColumnName("id_tipo_vehiculo");
            entity.Property(e => e.NombreModelo)
                .HasMaxLength(60)
                .HasColumnName("nombre_modelo");
            entity.Property(e => e.TipoCombustible)
                .HasMaxLength(15)
                .HasColumnName("tipo_combustible");
            entity.Property(e => e.Transmision)
                .HasMaxLength(15)
                .HasColumnName("transmision");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.ModelosVehiculos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_modelos_vehiculo_id_marca");

            entity.HasOne(d => d.IdTipoVehiculoNavigation).WithMany(p => p.ModelosVehiculos)
                .HasForeignKey(d => d.IdTipoVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_modelos_vehiculo_id_tipo_vehiculo");
        });

        modelBuilder.Entity<MovimientosCaja>(entity =>
        {
            entity.HasKey(e => e.IdMovimientoCaja);

            entity.ToTable("movimientos_caja");

            entity.HasIndex(e => e.IdPago, "IX_movimientos_caja_id_pago");

            entity.HasIndex(e => e.IdPagoProveedor, "IX_movimientos_caja_id_pago_proveedor");

            entity.HasIndex(e => e.IdTurnoCaja, "IX_movimientos_caja_id_turno_caja");

            entity.Property(e => e.IdMovimientoCaja).HasColumnName("id_movimiento_caja");
            entity.Property(e => e.Concepto)
                .HasMaxLength(150)
                .HasColumnName("concepto");
            entity.Property(e => e.FechaMovimiento)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_movimiento");
            entity.Property(e => e.IdPago).HasColumnName("id_pago");
            entity.Property(e => e.IdPagoProveedor).HasColumnName("id_pago_proveedor");
            entity.Property(e => e.IdTurnoCaja).HasColumnName("id_turno_caja");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(20)
                .HasColumnName("tipo_movimiento");

            entity.HasOne(d => d.IdPagoNavigation).WithMany(p => p.MovimientosCajas)
                .HasForeignKey(d => d.IdPago)
                .HasConstraintName("FK_movimientos_caja_id_pago");

            entity.HasOne(d => d.IdPagoProveedorNavigation).WithMany(p => p.MovimientosCajas)
                .HasForeignKey(d => d.IdPagoProveedor)
                .HasConstraintName("FK_movimientos_caja_id_pago_proveedor");

            entity.HasOne(d => d.IdTurnoCajaNavigation).WithMany(p => p.MovimientosCajas)
                .HasForeignKey(d => d.IdTurnoCaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_movimientos_caja_id_turno_caja");
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento);

            entity.ToTable("movimientos_inventario");

            entity.HasIndex(e => e.FechaMovimiento, "IX_movimientos_inventario_fecha");

            entity.HasIndex(e => e.IdAjuste, "IX_movimientos_inventario_id_ajuste");

            entity.HasIndex(e => e.IdAlmacenDestino, "IX_movimientos_inventario_id_almacen_destino");

            entity.HasIndex(e => e.IdAlmacenOrigen, "IX_movimientos_inventario_id_almacen_origen");

            entity.HasIndex(e => e.IdDevolucionProveedor, "IX_movimientos_inventario_id_devolucion_proveedor");

            entity.HasIndex(e => e.IdEmpleadoResponsable, "IX_movimientos_inventario_id_empleado_responsable");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_movimientos_inventario_id_orden_trabajo");

            entity.HasIndex(e => e.IdRecepcionCompra, "IX_movimientos_inventario_id_recepcion_compra");

            entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
            entity.Property(e => e.FechaMovimiento)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_movimiento");
            entity.Property(e => e.IdAjuste).HasColumnName("id_ajuste");
            entity.Property(e => e.IdAlmacenDestino).HasColumnName("id_almacen_destino");
            entity.Property(e => e.IdAlmacenOrigen).HasColumnName("id_almacen_origen");
            entity.Property(e => e.IdDevolucionProveedor).HasColumnName("id_devolucion_proveedor");
            entity.Property(e => e.IdEmpleadoResponsable).HasColumnName("id_empleado_responsable");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdRecepcionCompra).HasColumnName("id_recepcion_compra");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(250)
                .HasColumnName("observaciones");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(25)
                .HasColumnName("tipo_movimiento");

            entity.HasOne(d => d.IdAjusteNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdAjuste)
                .HasConstraintName("FK_movimientos_inventario_id_ajuste");

            entity.HasOne(d => d.IdAlmacenDestinoNavigation).WithMany(p => p.MovimientosInventarioIdAlmacenDestinoNavigations)
                .HasForeignKey(d => d.IdAlmacenDestino)
                .HasConstraintName("FK_movimientos_inventario_id_almacen_destino");

            entity.HasOne(d => d.IdAlmacenOrigenNavigation).WithMany(p => p.MovimientosInventarioIdAlmacenOrigenNavigations)
                .HasForeignKey(d => d.IdAlmacenOrigen)
                .HasConstraintName("FK_movimientos_inventario_id_almacen_origen");

            entity.HasOne(d => d.IdDevolucionProveedorNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdDevolucionProveedor)
                .HasConstraintName("FK_movimientos_inventario_id_devolucion_proveedor");

            entity.HasOne(d => d.IdEmpleadoResponsableNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdEmpleadoResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_movimientos_inventario_id_empleado_responsable");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK_movimientos_inventario_id_orden_trabajo");

            entity.HasOne(d => d.IdRecepcionCompraNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdRecepcionCompra)
                .HasConstraintName("FK_movimientos_inventario_id_recepcion_compra");
        });

        modelBuilder.Entity<ObservacionesDiagnostico>(entity =>
        {
            entity.HasKey(e => e.IdObservacionDiagnostico);

            entity.ToTable("observaciones_diagnostico");

            entity.HasIndex(e => e.IdDiagnostico, "IX_observaciones_diagnostico_id_diagnostico");

            entity.HasIndex(e => e.IdEmpleado, "IX_observaciones_diagnostico_id_empleado");

            entity.Property(e => e.IdObservacionDiagnostico).HasColumnName("id_observacion_diagnostico");
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Texto).HasColumnName("texto");
            entity.Property(e => e.TipoObservacion)
                .HasMaxLength(20)
                .HasColumnName("tipo_observacion");
            entity.Property(e => e.VisibleCliente).HasColumnName("visible_cliente");

            entity.HasOne(d => d.IdDiagnosticoNavigation).WithMany(p => p.ObservacionesDiagnosticos)
                .HasForeignKey(d => d.IdDiagnostico)
                .HasConstraintName("FK_observaciones_diagnostico_id_diagnostico");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.ObservacionesDiagnosticos)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_observaciones_diagnostico_id_empleado");
        });

        modelBuilder.Entity<OperacionesReparacion>(entity =>
        {
            entity.HasKey(e => e.IdOperacion);

            entity.ToTable("operaciones_reparacion");

            entity.HasIndex(e => new { e.IdOrdenServicio, e.Secuencia }, "uq_operaciones_reparacion_op").IsUnique();

            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(400)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaFin)
                .HasPrecision(0)
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.HorasEstimadas)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("horas_estimadas");
            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.NombreOperacion)
                .HasMaxLength(120)
                .HasColumnName("nombre_operacion");
            entity.Property(e => e.Secuencia).HasColumnName("secuencia");

            entity.HasOne(d => d.IdOrdenServicioNavigation).WithMany(p => p.OperacionesReparacions)
                .HasForeignKey(d => d.IdOrdenServicio)
                .HasConstraintName("FK_operaciones_reparacion_id_orden_servicio");
        });

        modelBuilder.Entity<OrdenServicio>(entity =>
        {
            entity.HasKey(e => e.IdOrdenServicio);

            entity.ToTable("orden_servicios");

            entity.HasIndex(e => e.IdDetalleCotizacion, "IX_orden_servicios_id_detalle_cotizacion");

            entity.HasIndex(e => e.IdServicio, "IX_orden_servicios_id_servicio");

            entity.HasIndex(e => new { e.IdOrdenTrabajo, e.IdServicio }, "uq_orden_servicios_os").IsUnique();

            entity.Property(e => e.IdOrdenServicio).HasColumnName("id_orden_servicio");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaFin)
                .HasPrecision(0)
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdDetalleCotizacion).HasColumnName("id_detalle_cotizacion");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.PrecioAplicado)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("precio_aplicado");

            entity.HasOne(d => d.IdDetalleCotizacionNavigation).WithMany(p => p.OrdenServicios)
                .HasForeignKey(d => d.IdDetalleCotizacion)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_orden_servicios_id_detalle_cotizacion");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.OrdenServicios)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orden_servicios_id_orden_trabajo");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.OrdenServicios)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orden_servicios_id_servicio");
        });

        modelBuilder.Entity<OrdenesCompra>(entity =>
        {
            entity.HasKey(e => e.IdOrdenCompra);

            entity.ToTable("ordenes_compra");

            entity.HasIndex(e => e.IdAlmacenDestino, "IX_ordenes_compra_id_almacen_destino");

            entity.HasIndex(e => e.IdEmpleadoCompra, "IX_ordenes_compra_id_empleado_compra");

            entity.HasIndex(e => e.IdProveedor, "IX_ordenes_compra_id_proveedor");

            entity.HasIndex(e => e.IdRequisicion, "IX_ordenes_compra_id_requisicion");

            entity.HasIndex(e => e.FolioOc, "uq_ordenes_compra_folio_oc").IsUnique();

            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.CondicionesPago)
                .HasMaxLength(60)
                .HasColumnName("condiciones_pago");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("borrador")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaEmision)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_emision");
            entity.Property(e => e.FechaEntregaEstimada).HasColumnName("fecha_entrega_estimada");
            entity.Property(e => e.FolioOc)
                .HasMaxLength(20)
                .HasColumnName("folio_oc");
            entity.Property(e => e.IdAlmacenDestino).HasColumnName("id_almacen_destino");
            entity.Property(e => e.IdEmpleadoCompra).HasColumnName("id_empleado_compra");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.IdRequisicion).HasColumnName("id_requisicion");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("MXN")
                .IsFixedLength()
                .HasColumnName("moneda");

            entity.HasOne(d => d.IdAlmacenDestinoNavigation).WithMany(p => p.OrdenesCompras)
                .HasForeignKey(d => d.IdAlmacenDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_compra_id_almacen_destino");

            entity.HasOne(d => d.IdEmpleadoCompraNavigation).WithMany(p => p.OrdenesCompras)
                .HasForeignKey(d => d.IdEmpleadoCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_compra_id_empleado_compra");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.OrdenesCompras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_compra_id_proveedor");

            entity.HasOne(d => d.IdRequisicionNavigation).WithMany(p => p.OrdenesCompras)
                .HasForeignKey(d => d.IdRequisicion)
                .HasConstraintName("FK_ordenes_compra_id_requisicion");
        });

        modelBuilder.Entity<OrdenesTrabajo>(entity =>
        {
            entity.HasKey(e => e.IdOrdenTrabajo);

            entity.ToTable("ordenes_trabajo");

            entity.HasIndex(e => e.FechaApertura, "IX_ordenes_trabajo_fecha_apertura");

            entity.HasIndex(e => e.IdEmpleadoAsesor, "IX_ordenes_trabajo_id_empleado_asesor");

            entity.HasIndex(e => e.IdEstadoOrden, "IX_ordenes_trabajo_id_estado_orden");

            entity.HasIndex(e => e.FolioOrden, "uq_ordenes_trabajo_folio_orden").IsUnique();

            entity.HasIndex(e => e.IdRecepcion, "uq_ordenes_trabajo_id_recepcion").IsUnique();

            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.FechaApertura)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_apertura");
            entity.Property(e => e.FechaCierre)
                .HasPrecision(0)
                .HasColumnName("fecha_cierre");
            entity.Property(e => e.FechaPromesaEntrega)
                .HasPrecision(0)
                .HasColumnName("fecha_promesa_entrega");
            entity.Property(e => e.FolioOrden)
                .HasMaxLength(20)
                .HasColumnName("folio_orden");
            entity.Property(e => e.IdEmpleadoAsesor).HasColumnName("id_empleado_asesor");
            entity.Property(e => e.IdEstadoOrden).HasColumnName("id_estado_orden");
            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(10)
                .HasDefaultValue("normal")
                .HasColumnName("prioridad");
            entity.Property(e => e.TipoOrden)
                .HasMaxLength(15)
                .HasColumnName("tipo_orden");

            entity.HasOne(d => d.IdEmpleadoAsesorNavigation).WithMany(p => p.OrdenesTrabajos)
                .HasForeignKey(d => d.IdEmpleadoAsesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_trabajo_id_empleado_asesor");

            entity.HasOne(d => d.IdEstadoOrdenNavigation).WithMany(p => p.OrdenesTrabajos)
                .HasForeignKey(d => d.IdEstadoOrden)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_trabajo_id_estado_orden");

            entity.HasOne(d => d.IdRecepcionNavigation).WithOne(p => p.OrdenesTrabajo)
                .HasForeignKey<OrdenesTrabajo>(d => d.IdRecepcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordenes_trabajo_id_recepcion");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago);

            entity.ToTable("pagos");

            entity.HasIndex(e => e.FechaPago, "IX_pagos_fecha_pago");

            entity.HasIndex(e => e.IdCliente, "IX_pagos_id_cliente");

            entity.HasIndex(e => e.IdFactura, "IX_pagos_id_factura");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_pagos_id_orden_trabajo");

            entity.HasIndex(e => e.IdTurnoCaja, "IX_pagos_id_turno_caja");

            entity.HasIndex(e => e.FolioRecibo, "uq_pagos_folio_recibo").IsUnique();

            entity.Property(e => e.IdPago).HasColumnName("id_pago");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("aplicado")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaPago)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.FolioRecibo)
                .HasMaxLength(20)
                .HasColumnName("folio_recibo");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdFactura).HasColumnName("id_factura");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdTurnoCaja).HasColumnName("id_turno_caja");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .HasColumnName("observaciones");
            entity.Property(e => e.TipoPago)
                .HasMaxLength(15)
                .HasColumnName("tipo_pago");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_id_cliente");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdFactura)
                .HasConstraintName("FK_pagos_id_factura");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_id_orden_trabajo");

            entity.HasOne(d => d.IdTurnoCajaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdTurnoCaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_id_turno_caja");
        });

        modelBuilder.Entity<PagosProveedor>(entity =>
        {
            entity.HasKey(e => e.IdPagoProveedor);

            entity.ToTable("pagos_proveedor");

            entity.HasIndex(e => e.IdEmpleadoRegistra, "IX_pagos_proveedor_id_empleado_registra");

            entity.HasIndex(e => e.IdFacturaProveedor, "IX_pagos_proveedor_id_factura_proveedor");

            entity.HasIndex(e => e.IdMetodoPago, "IX_pagos_proveedor_id_metodo_pago");

            entity.Property(e => e.IdPagoProveedor).HasColumnName("id_pago_proveedor");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("programado")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaPago)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdEmpleadoRegistra).HasColumnName("id_empleado_registra");
            entity.Property(e => e.IdFacturaProveedor).HasColumnName("id_factura_proveedor");
            entity.Property(e => e.IdMetodoPago).HasColumnName("id_metodo_pago");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Referencia)
                .HasMaxLength(60)
                .HasColumnName("referencia");

            entity.HasOne(d => d.IdEmpleadoRegistraNavigation).WithMany(p => p.PagosProveedors)
                .HasForeignKey(d => d.IdEmpleadoRegistra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_proveedor_id_empleado_registra");

            entity.HasOne(d => d.IdFacturaProveedorNavigation).WithMany(p => p.PagosProveedors)
                .HasForeignKey(d => d.IdFacturaProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_proveedor_id_factura_proveedor");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.PagosProveedors)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_proveedor_id_metodo_pago");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso);

            entity.ToTable("permisos");

            entity.HasIndex(e => e.ClavePermiso, "uq_permisos_clave_permiso").IsUnique();

            entity.Property(e => e.IdPermiso).HasColumnName("id_permiso");
            entity.Property(e => e.Accion)
                .HasMaxLength(20)
                .HasColumnName("accion");
            entity.Property(e => e.ClavePermiso)
                .HasMaxLength(60)
                .HasColumnName("clave_permiso");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Modulo)
                .HasMaxLength(40)
                .HasColumnName("modulo");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor);

            entity.ToTable("proveedores");

            entity.HasIndex(e => e.Rfc, "uq_proveedores_rfc").IsUnique();

            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.Calificacion)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("calificacion");
            entity.Property(e => e.DiasCredito).HasColumnName("dias_credito");
            entity.Property(e => e.DireccionFiscal)
                .HasMaxLength(250)
                .HasColumnName("direccion_fiscal");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("activo")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaAlta)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_alta");
            entity.Property(e => e.LimiteCredito)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("limite_credito");
            entity.Property(e => e.NombreComercial)
                .HasMaxLength(100)
                .HasColumnName("nombre_comercial");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("razon_social");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("rfc");
            entity.Property(e => e.TipoProveedor)
                .HasMaxLength(20)
                .HasColumnName("tipo_proveedor");
        });

        modelBuilder.Entity<PruebasCalidad>(entity =>
        {
            entity.HasKey(e => e.IdPruebaCalidad);

            entity.ToTable("pruebas_calidad");

            entity.HasIndex(e => e.IdEmpleadoCalidad, "IX_pruebas_calidad_id_empleado_calidad");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_pruebas_calidad_id_orden_trabajo");

            entity.Property(e => e.IdPruebaCalidad).HasColumnName("id_prueba_calidad");
            entity.Property(e => e.FechaPrueba)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_prueba");
            entity.Property(e => e.IdEmpleadoCalidad).HasColumnName("id_empleado_calidad");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.KilometrosRecorridos)
                .HasColumnType("decimal(6, 1)")
                .HasColumnName("kilometros_recorridos");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .HasColumnName("observaciones");
            entity.Property(e => e.RequiereRetrabajo).HasColumnName("requiere_retrabajo");
            entity.Property(e => e.Resultado)
                .HasMaxLength(15)
                .HasColumnName("resultado");
            entity.Property(e => e.TipoPrueba)
                .HasMaxLength(20)
                .HasColumnName("tipo_prueba");

            entity.HasOne(d => d.IdEmpleadoCalidadNavigation).WithMany(p => p.PruebasCalidads)
                .HasForeignKey(d => d.IdEmpleadoCalidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pruebas_calidad_id_empleado_calidad");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.PruebasCalidads)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pruebas_calidad_id_orden_trabajo");
        });

        modelBuilder.Entity<Puesto>(entity =>
        {
            entity.HasKey(e => e.IdPuesto);

            entity.ToTable("puestos");

            entity.HasIndex(e => e.NombrePuesto, "uq_puestos_nombre_puesto").IsUnique();

            entity.Property(e => e.IdPuesto).HasColumnName("id_puesto");
            entity.Property(e => e.Area)
                .HasMaxLength(30)
                .HasColumnName("area");
            entity.Property(e => e.NombrePuesto)
                .HasMaxLength(60)
                .HasColumnName("nombre_puesto");
            entity.Property(e => e.RequiereCertificacion).HasColumnName("requiere_certificacion");
            entity.Property(e => e.SalarioDiarioMaximo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_diario_maximo");
            entity.Property(e => e.SalarioDiarioMinimo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_diario_minimo");
        });

        modelBuilder.Entity<Recepcione>(entity =>
        {
            entity.HasKey(e => e.IdRecepcion);

            entity.ToTable("recepciones");

            entity.HasIndex(e => e.IdCliente, "IX_recepciones_id_cliente");

            entity.HasIndex(e => e.IdEmpleadoRecepciona, "IX_recepciones_id_empleado_recepciona");

            entity.HasIndex(e => e.IdVehiculo, "IX_recepciones_id_vehiculo");

            entity.HasIndex(e => e.FolioRecepcion, "uq_recepciones_folio_recepcion").IsUnique();

            entity.HasIndex(e => e.IdCita, "uq_recepciones_id_cita")
                .IsUnique()
                .HasFilter("([id_cita] IS NOT NULL)");

            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("abierta")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaHoraRecepcion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_hora_recepcion");
            entity.Property(e => e.FolioRecepcion)
                .HasMaxLength(20)
                .HasColumnName("folio_recepcion");
            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdEmpleadoRecepciona).HasColumnName("id_empleado_recepciona");
            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.MotivoIngreso)
                .HasMaxLength(300)
                .HasColumnName("motivo_ingreso");
            entity.Property(e => e.NivelCombustible)
                .HasMaxLength(10)
                .HasColumnName("nivel_combustible");
            entity.Property(e => e.ObjetosPersonales)
                .HasMaxLength(300)
                .HasColumnName("objetos_personales");

            entity.HasOne(d => d.IdCitaNavigation).WithOne(p => p.Recepcione)
                .HasForeignKey<Recepcione>(d => d.IdCita)
                .HasConstraintName("FK_recepciones_id_cita");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Recepciones)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recepciones_id_cliente");

            entity.HasOne(d => d.IdEmpleadoRecepcionaNavigation).WithMany(p => p.Recepciones)
                .HasForeignKey(d => d.IdEmpleadoRecepciona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recepciones_id_empleado_recepciona");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.Recepciones)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recepciones_id_vehiculo");
        });

        modelBuilder.Entity<RecepcionesCompra>(entity =>
        {
            entity.HasKey(e => e.IdRecepcionCompra);

            entity.ToTable("recepciones_compra");

            entity.HasIndex(e => e.IdEmpleadoRecibe, "IX_recepciones_compra_id_empleado_recibe");

            entity.HasIndex(e => e.IdOrdenCompra, "IX_recepciones_compra_id_orden_compra");

            entity.Property(e => e.IdRecepcionCompra).HasColumnName("id_recepcion_compra");
            entity.Property(e => e.Estatus)
                .HasMaxLength(20)
                .HasColumnName("estatus");
            entity.Property(e => e.FechaRecepcion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_recepcion");
            entity.Property(e => e.FolioRemision)
                .HasMaxLength(30)
                .HasColumnName("folio_remision");
            entity.Property(e => e.IdEmpleadoRecibe).HasColumnName("id_empleado_recibe");
            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdEmpleadoRecibeNavigation).WithMany(p => p.RecepcionesCompras)
                .HasForeignKey(d => d.IdEmpleadoRecibe)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recepciones_compra_id_empleado_recibe");

            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.RecepcionesCompras)
                .HasForeignKey(d => d.IdOrdenCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recepciones_compra_id_orden_compra");
        });

        modelBuilder.Entity<ReclamacionesGarantium>(entity =>
        {
            entity.HasKey(e => e.IdReclamacion);

            entity.ToTable("reclamaciones_garantia");

            entity.HasIndex(e => e.IdEmpleadoDictamina, "IX_reclamaciones_garantia_id_empleado_dictamina");

            entity.HasIndex(e => e.IdGarantia, "IX_reclamaciones_garantia_id_garantia");

            entity.HasIndex(e => e.IdOrdenTrabajoAtencion, "IX_reclamaciones_garantia_id_orden_trabajo_atencion");

            entity.Property(e => e.IdReclamacion).HasColumnName("id_reclamacion");
            entity.Property(e => e.DescripcionProblema)
                .HasMaxLength(500)
                .HasColumnName("descripcion_problema");
            entity.Property(e => e.Dictamen)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("dictamen");
            entity.Property(e => e.FechaReclamacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_reclamacion");
            entity.Property(e => e.FechaResolucion)
                .HasPrecision(0)
                .HasColumnName("fecha_resolucion");
            entity.Property(e => e.IdEmpleadoDictamina).HasColumnName("id_empleado_dictamina");
            entity.Property(e => e.IdGarantia).HasColumnName("id_garantia");
            entity.Property(e => e.IdOrdenTrabajoAtencion).HasColumnName("id_orden_trabajo_atencion");
            entity.Property(e => e.JustificacionDictamen)
                .HasMaxLength(500)
                .HasColumnName("justificacion_dictamen");
            entity.Property(e => e.KilometrajeReclamo).HasColumnName("kilometraje_reclamo");

            entity.HasOne(d => d.IdEmpleadoDictaminaNavigation).WithMany(p => p.ReclamacionesGarantia)
                .HasForeignKey(d => d.IdEmpleadoDictamina)
                .HasConstraintName("FK_reclamaciones_garantia_id_empleado_dictamina");

            entity.HasOne(d => d.IdGarantiaNavigation).WithMany(p => p.ReclamacionesGarantia)
                .HasForeignKey(d => d.IdGarantia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reclamaciones_garantia_id_garantia");

            entity.HasOne(d => d.IdOrdenTrabajoAtencionNavigation).WithMany(p => p.ReclamacionesGarantia)
                .HasForeignKey(d => d.IdOrdenTrabajoAtencion)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_reclamaciones_garantia_id_orden_trabajo_atencion");
        });

        modelBuilder.Entity<RecordatoriosCliente>(entity =>
        {
            entity.HasKey(e => e.IdRecordatorio);

            entity.ToTable("recordatorios_cliente");

            entity.HasIndex(e => e.IdCliente, "IX_recordatorios_cliente_id_cliente");

            entity.HasIndex(e => e.IdContactoCliente, "IX_recordatorios_cliente_id_contacto_cliente");

            entity.HasIndex(e => e.IdMantenimiento, "IX_recordatorios_cliente_id_mantenimiento");

            entity.Property(e => e.IdRecordatorio).HasColumnName("id_recordatorio");
            entity.Property(e => e.Canal)
                .HasMaxLength(15)
                .HasColumnName("canal");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("programado")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaEnvio)
                .HasPrecision(0)
                .HasColumnName("fecha_envio");
            entity.Property(e => e.FechaProgramada)
                .HasPrecision(0)
                .HasColumnName("fecha_programada");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdContactoCliente).HasColumnName("id_contacto_cliente");
            entity.Property(e => e.IdMantenimiento).HasColumnName("id_mantenimiento");
            entity.Property(e => e.Mensaje)
                .HasMaxLength(500)
                .HasColumnName("mensaje");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.RecordatoriosClientes)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recordatorios_cliente_id_cliente");

            entity.HasOne(d => d.IdContactoClienteNavigation).WithMany(p => p.RecordatoriosClientes)
                .HasForeignKey(d => d.IdContactoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recordatorios_cliente_id_contacto_cliente");

            entity.HasOne(d => d.IdMantenimientoNavigation).WithMany(p => p.RecordatoriosClientes)
                .HasForeignKey(d => d.IdMantenimiento)
                .HasConstraintName("FK_recordatorios_cliente_id_mantenimiento");
        });

        modelBuilder.Entity<Refaccione>(entity =>
        {
            entity.HasKey(e => e.IdRefaccion);

            entity.ToTable("refacciones");

            entity.HasIndex(e => e.IdCategoriaRefaccion, "IX_refacciones_id_categoria_refaccion");

            entity.HasIndex(e => e.IdImpuesto, "IX_refacciones_id_impuesto");

            entity.HasIndex(e => e.IdUnidadMedida, "IX_refacciones_id_unidad_medida");

            entity.HasIndex(e => e.Sku, "uq_refacciones_sku").IsUnique();

            entity.Property(e => e.IdRefaccion).HasColumnName("id_refaccion");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CostoPromedio)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("costo_promedio");
            entity.Property(e => e.Fabricante)
                .HasMaxLength(60)
                .HasColumnName("fabricante");
            entity.Property(e => e.IdCategoriaRefaccion).HasColumnName("id_categoria_refaccion");
            entity.Property(e => e.IdImpuesto).HasColumnName("id_impuesto");
            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");
            entity.Property(e => e.NombreRefaccion)
                .HasMaxLength(150)
                .HasColumnName("nombre_refaccion");
            entity.Property(e => e.NumeroParteFabricante)
                .HasMaxLength(40)
                .HasColumnName("numero_parte_fabricante");
            entity.Property(e => e.PrecioVenta)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("precio_venta");
            entity.Property(e => e.Sku)
                .HasMaxLength(30)
                .HasColumnName("sku");
            entity.Property(e => e.StockMaximo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("stock_maximo");
            entity.Property(e => e.StockMinimo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("stock_minimo");

            entity.HasOne(d => d.IdCategoriaRefaccionNavigation).WithMany(p => p.Refacciones)
                .HasForeignKey(d => d.IdCategoriaRefaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_refacciones_id_categoria_refaccion");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.Refacciones)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_refacciones_id_impuesto");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.Refacciones)
                .HasForeignKey(d => d.IdUnidadMedida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_refacciones_id_unidad_medida");
        });

        modelBuilder.Entity<RequisicionesRefaccione>(entity =>
        {
            entity.HasKey(e => e.IdRequisicion);

            entity.ToTable("requisiciones_refacciones");

            entity.HasIndex(e => e.IdEmpleadoAutoriza, "IX_requisiciones_refacciones_id_empleado_autoriza");

            entity.HasIndex(e => e.IdEmpleadoSolicita, "IX_requisiciones_refacciones_id_empleado_solicita");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_requisiciones_refacciones_id_orden_trabajo");

            entity.HasIndex(e => e.FolioRequisicion, "uq_requisiciones_refacciones_folio_requisicion").IsUnique();

            entity.Property(e => e.IdRequisicion).HasColumnName("id_requisicion");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("solicitada")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.FolioRequisicion)
                .HasMaxLength(20)
                .HasColumnName("folio_requisicion");
            entity.Property(e => e.IdEmpleadoAutoriza).HasColumnName("id_empleado_autoriza");
            entity.Property(e => e.IdEmpleadoSolicita).HasColumnName("id_empleado_solicita");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.Justificacion)
                .HasMaxLength(300)
                .HasColumnName("justificacion");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(10)
                .HasColumnName("prioridad");

            entity.HasOne(d => d.IdEmpleadoAutorizaNavigation).WithMany(p => p.RequisicionesRefaccioneIdEmpleadoAutorizaNavigations)
                .HasForeignKey(d => d.IdEmpleadoAutoriza)
                .HasConstraintName("FK_requisiciones_refacciones_id_empleado_autoriza");

            entity.HasOne(d => d.IdEmpleadoSolicitaNavigation).WithMany(p => p.RequisicionesRefaccioneIdEmpleadoSolicitaNavigations)
                .HasForeignKey(d => d.IdEmpleadoSolicita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_requisiciones_refacciones_id_empleado_solicita");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.RequisicionesRefacciones)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK_requisiciones_refacciones_id_orden_trabajo");
        });

        modelBuilder.Entity<ReservasRefaccione>(entity =>
        {
            entity.HasKey(e => e.IdReserva);

            entity.ToTable("reservas_refacciones");

            entity.HasIndex(e => e.IdAlmacen, "IX_reservas_refacciones_id_almacen");

            entity.HasIndex(e => e.IdEmpleadoSolicita, "IX_reservas_refacciones_id_empleado_solicita");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_reservas_refacciones_id_orden_trabajo");

            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");
            entity.Property(e => e.Estatus)
                .HasMaxLength(20)
                .HasDefaultValue("activa")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaReserva)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_reserva");
            entity.Property(e => e.FechaVencimiento)
                .HasPrecision(0)
                .HasColumnName("fecha_vencimiento");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.IdEmpleadoSolicita).HasColumnName("id_empleado_solicita");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.ReservasRefacciones)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_refacciones_id_almacen");

            entity.HasOne(d => d.IdEmpleadoSolicitaNavigation).WithMany(p => p.ReservasRefacciones)
                .HasForeignKey(d => d.IdEmpleadoSolicita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_refacciones_id_empleado_solicita");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.ReservasRefacciones)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_refacciones_id_orden_trabajo");
        });

        modelBuilder.Entity<ResultadosChecklist>(entity =>
        {
            entity.HasKey(e => e.IdResultadoChecklist);

            entity.ToTable("resultados_checklist");

            entity.HasIndex(e => e.IdChecklistItem, "IX_resultados_checklist_id_checklist_item");

            entity.HasIndex(e => new { e.IdChecklistOrden, e.IdChecklistItem }, "uq_resultados_checklist_rc").IsUnique();

            entity.Property(e => e.IdResultadoChecklist).HasColumnName("id_resultado_checklist");
            entity.Property(e => e.IdChecklistItem).HasColumnName("id_checklist_item");
            entity.Property(e => e.IdChecklistOrden).HasColumnName("id_checklist_orden");
            entity.Property(e => e.Observacion)
                .HasMaxLength(250)
                .HasColumnName("observacion");
            entity.Property(e => e.Resultado)
                .HasMaxLength(15)
                .HasColumnName("resultado");
            entity.Property(e => e.ValorMedido)
                .HasMaxLength(60)
                .HasColumnName("valor_medido");

            entity.HasOne(d => d.IdChecklistItemNavigation).WithMany(p => p.ResultadosChecklists)
                .HasForeignKey(d => d.IdChecklistItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_resultados_checklist_id_checklist_item");

            entity.HasOne(d => d.IdChecklistOrdenNavigation).WithMany(p => p.ResultadosChecklists)
                .HasForeignKey(d => d.IdChecklistOrden)
                .HasConstraintName("FK_resultados_checklist_id_checklist_orden");
        });

        modelBuilder.Entity<ResultadosPrueba>(entity =>
        {
            entity.HasKey(e => e.IdResultadoPrueba);

            entity.ToTable("resultados_pruebas");

            entity.HasIndex(e => e.IdDiagnostico, "IX_resultados_pruebas_id_diagnostico");

            entity.HasIndex(e => e.IdPruebaDiagnostico, "IX_resultados_pruebas_id_prueba_diagnostico");

            entity.HasIndex(e => e.IdUnidadMedida, "IX_resultados_pruebas_id_unidad_medida");

            entity.Property(e => e.IdResultadoPrueba).HasColumnName("id_resultado_prueba");
            entity.Property(e => e.DentroDeRango).HasColumnName("dentro_de_rango");
            entity.Property(e => e.FechaPrueba)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_prueba");
            entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
            entity.Property(e => e.IdPruebaDiagnostico).HasColumnName("id_prueba_diagnostico");
            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");
            entity.Property(e => e.Observacion)
                .HasMaxLength(250)
                .HasColumnName("observacion");
            entity.Property(e => e.ParametroMedido)
                .HasMaxLength(60)
                .HasColumnName("parametro_medido");
            entity.Property(e => e.RangoMaximo)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("rango_maximo");
            entity.Property(e => e.RangoMinimo)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("rango_minimo");
            entity.Property(e => e.ValorMedido)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("valor_medido");

            entity.HasOne(d => d.IdDiagnosticoNavigation).WithMany(p => p.ResultadosPruebas)
                .HasForeignKey(d => d.IdDiagnostico)
                .HasConstraintName("FK_resultados_pruebas_id_diagnostico");

            entity.HasOne(d => d.IdPruebaDiagnosticoNavigation).WithMany(p => p.ResultadosPruebas)
                .HasForeignKey(d => d.IdPruebaDiagnostico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_resultados_pruebas_id_prueba_diagnostico");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.ResultadosPruebas)
                .HasForeignKey(d => d.IdUnidadMedida)
                .HasConstraintName("FK_resultados_pruebas_id_unidad_medida");
        });

        modelBuilder.Entity<RolPermiso>(entity =>
        {
            entity.HasKey(e => new { e.IdRol, e.IdPermiso });

            entity.ToTable("rol_permiso");

            entity.HasIndex(e => e.IdPermiso, "IX_rol_permiso_id_permiso");

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.IdPermiso).HasColumnName("id_permiso");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_asignacion");

            entity.HasOne(d => d.IdPermisoNavigation).WithMany(p => p.RolPermisos)
                .HasForeignKey(d => d.IdPermiso)
                .HasConstraintName("FK_rol_permiso_id_permiso");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolPermisos)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK_rol_permiso_id_rol");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol);

            entity.ToTable("roles");

            entity.HasIndex(e => e.NombreRol, "uq_roles_nombre_rol").IsUnique();

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsSistema).HasColumnName("es_sistema");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(40)
                .HasColumnName("nombre_rol");
        });

        modelBuilder.Entity<SeguimientosCliente>(entity =>
        {
            entity.HasKey(e => e.IdSeguimiento);

            entity.ToTable("seguimientos_cliente");

            entity.HasIndex(e => e.IdCliente, "IX_seguimientos_cliente_id_cliente");

            entity.HasIndex(e => e.IdEmpleado, "IX_seguimientos_cliente_id_empleado");

            entity.HasIndex(e => e.IdOrdenTrabajo, "IX_seguimientos_cliente_id_orden_trabajo");

            entity.HasIndex(e => e.IdReclamacion, "IX_seguimientos_cliente_id_reclamacion");

            entity.Property(e => e.IdSeguimiento).HasColumnName("id_seguimiento");
            entity.Property(e => e.Canal)
                .HasMaxLength(15)
                .HasColumnName("canal");
            entity.Property(e => e.Estatus)
                .HasMaxLength(10)
                .HasDefaultValue("abierto")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaContacto)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_contacto");
            entity.Property(e => e.FechaProximoContacto).HasColumnName("fecha_proximo_contacto");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdOrdenTrabajo).HasColumnName("id_orden_trabajo");
            entity.Property(e => e.IdReclamacion).HasColumnName("id_reclamacion");
            entity.Property(e => e.Resultado)
                .HasMaxLength(300)
                .HasColumnName("resultado");
            entity.Property(e => e.TipoSeguimiento)
                .HasMaxLength(20)
                .HasColumnName("tipo_seguimiento");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.SeguimientosClientes)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_seguimientos_cliente_id_cliente");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.SeguimientosClientes)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_seguimientos_cliente_id_empleado");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.SeguimientosClientes)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK_seguimientos_cliente_id_orden_trabajo");

            entity.HasOne(d => d.IdReclamacionNavigation).WithMany(p => p.SeguimientosClientes)
                .HasForeignKey(d => d.IdReclamacion)
                .HasConstraintName("FK_seguimientos_cliente_id_reclamacion");
        });

        modelBuilder.Entity<Sesione>(entity =>
        {
            entity.HasKey(e => e.IdSesion);

            entity.ToTable("sesiones");

            entity.HasIndex(e => e.IdUsuario, "IX_sesiones_id_usuario");

            entity.HasIndex(e => e.TokenHash, "uq_sesiones_token_hash").IsUnique();

            entity.Property(e => e.IdSesion).HasColumnName("id_sesion");
            entity.Property(e => e.AgenteUsuario)
                .HasMaxLength(250)
                .HasColumnName("agente_usuario");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("direccion_ip");
            entity.Property(e => e.FechaCierre)
                .HasPrecision(0)
                .HasColumnName("fecha_cierre");
            entity.Property(e => e.FechaExpiracion)
                .HasPrecision(0)
                .HasColumnName("fecha_expiracion");
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.MotivoCierre)
                .HasMaxLength(20)
                .HasColumnName("motivo_cierre");
            entity.Property(e => e.TokenHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("token_hash");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Sesiones)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sesiones_id_usuario");
        });

        modelBuilder.Entity<TareaEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdTareaEmpleado);

            entity.ToTable("tarea_empleado");

            entity.HasIndex(e => e.IdEmpleado, "IX_tarea_empleado_id_empleado");

            entity.HasIndex(e => new { e.IdTarea, e.IdEmpleado }, "uq_tarea_empleado_te").IsUnique();

            entity.Property(e => e.IdTareaEmpleado).HasColumnName("id_tarea_empleado");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_asignacion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTarea).HasColumnName("id_tarea");
            entity.Property(e => e.RolEnTarea)
                .HasMaxLength(15)
                .HasColumnName("rol_en_tarea");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.TareaEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tarea_empleado_id_empleado");

            entity.HasOne(d => d.IdTareaNavigation).WithMany(p => p.TareaEmpleados)
                .HasForeignKey(d => d.IdTarea)
                .HasConstraintName("FK_tarea_empleado_id_tarea");
        });

        modelBuilder.Entity<TareasReparacion>(entity =>
        {
            entity.HasKey(e => e.IdTarea);

            entity.ToTable("tareas_reparacion");

            entity.HasIndex(e => e.IdFalla, "IX_tareas_reparacion_id_falla");

            entity.HasIndex(e => new { e.IdOperacion, e.Secuencia }, "uq_tareas_reparacion_tar").IsUnique();

            entity.Property(e => e.IdTarea).HasColumnName("id_tarea");
            entity.Property(e => e.DescripcionTarea)
                .HasMaxLength(250)
                .HasColumnName("descripcion_tarea");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("pendiente")
                .HasColumnName("estatus");
            entity.Property(e => e.HorasEstimadas)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("horas_estimadas");
            entity.Property(e => e.IdFalla).HasColumnName("id_falla");
            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.RequiereRefaccion).HasColumnName("requiere_refaccion");
            entity.Property(e => e.Secuencia).HasColumnName("secuencia");

            entity.HasOne(d => d.IdFallaNavigation).WithMany(p => p.TareasReparacions)
                .HasForeignKey(d => d.IdFalla)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_tareas_reparacion_id_falla");

            entity.HasOne(d => d.IdOperacionNavigation).WithMany(p => p.TareasReparacions)
                .HasForeignKey(d => d.IdOperacion)
                .HasConstraintName("FK_tareas_reparacion_id_operacion");
        });

        modelBuilder.Entity<TiemposTrabajo>(entity =>
        {
            entity.HasKey(e => e.IdTiempoTrabajo);

            entity.ToTable("tiempos_trabajo");

            entity.HasIndex(e => e.IdTareaEmpleado, "IX_tiempos_trabajo_id_tarea_empleado");

            entity.Property(e => e.IdTiempoTrabajo).HasColumnName("id_tiempo_trabajo");
            entity.Property(e => e.HoraFin)
                .HasPrecision(0)
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("hora_inicio");
            entity.Property(e => e.IdTareaEmpleado).HasColumnName("id_tarea_empleado");
            entity.Property(e => e.Observacion)
                .HasMaxLength(200)
                .HasColumnName("observacion");
            entity.Property(e => e.TipoRegistro)
                .HasMaxLength(20)
                .HasColumnName("tipo_registro");

            entity.HasOne(d => d.IdTareaEmpleadoNavigation).WithMany(p => p.TiemposTrabajos)
                .HasForeignKey(d => d.IdTareaEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tiempos_trabajo_id_tarea_empleado");
        });

        modelBuilder.Entity<TiposVehiculo>(entity =>
        {
            entity.HasKey(e => e.IdTipoVehiculo);

            entity.ToTable("tipos_vehiculo");

            entity.HasIndex(e => e.NombreTipo, "uq_tipos_vehiculo_nombre_tipo").IsUnique();

            entity.Property(e => e.IdTipoVehiculo).HasColumnName("id_tipo_vehiculo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(120)
                .HasColumnName("descripcion");
            entity.Property(e => e.FactorComplejidad)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("factor_complejidad");
            entity.Property(e => e.NombreTipo)
                .HasMaxLength(40)
                .HasColumnName("nombre_tipo");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno);

            entity.ToTable("turnos");

            entity.HasIndex(e => e.NombreTurno, "uq_turnos_nombre_turno").IsUnique();

            entity.Property(e => e.IdTurno).HasColumnName("id_turno");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.HoraFin)
                .HasPrecision(0)
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("hora_inicio");
            entity.Property(e => e.MinutosDescanso)
                .HasDefaultValue((short)60)
                .HasColumnName("minutos_descanso");
            entity.Property(e => e.NombreTurno)
                .HasMaxLength(30)
                .HasColumnName("nombre_turno");
        });

        modelBuilder.Entity<TurnosCaja>(entity =>
        {
            entity.HasKey(e => e.IdTurnoCaja);

            entity.ToTable("turnos_caja");

            entity.HasIndex(e => e.IdCaja, "IX_turnos_caja_id_caja");

            entity.HasIndex(e => e.IdEmpleadoCajero, "IX_turnos_caja_id_empleado_cajero");

            entity.Property(e => e.IdTurnoCaja).HasColumnName("id_turno_caja");
            entity.Property(e => e.EfectivoDeclaradoCierre)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("efectivo_declarado_cierre");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("abierto")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaApertura)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_apertura");
            entity.Property(e => e.FechaCierre)
                .HasPrecision(0)
                .HasColumnName("fecha_cierre");
            entity.Property(e => e.FondoInicial)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("fondo_inicial");
            entity.Property(e => e.IdCaja).HasColumnName("id_caja");
            entity.Property(e => e.IdEmpleadoCajero).HasColumnName("id_empleado_cajero");

            entity.HasOne(d => d.IdCajaNavigation).WithMany(p => p.TurnosCajas)
                .HasForeignKey(d => d.IdCaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_turnos_caja_id_caja");

            entity.HasOne(d => d.IdEmpleadoCajeroNavigation).WithMany(p => p.TurnosCajas)
                .HasForeignKey(d => d.IdEmpleadoCajero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_turnos_caja_id_empleado_cajero");
        });

        modelBuilder.Entity<UbicacionesAlmacen>(entity =>
        {
            entity.HasKey(e => e.IdUbicacion);

            entity.ToTable("ubicaciones_almacen");

            entity.HasIndex(e => new { e.IdAlmacen, e.CodigoUbicacion }, "uq_ubicaciones_almacen_ubi").IsUnique();

            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");
            entity.Property(e => e.CapacidadMaxima)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("capacidad_maxima");
            entity.Property(e => e.CodigoUbicacion)
                .HasMaxLength(20)
                .HasColumnName("codigo_ubicacion");
            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .HasColumnName("estante");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.Nivel)
                .HasMaxLength(10)
                .HasColumnName("nivel");
            entity.Property(e => e.Pasillo)
                .HasMaxLength(10)
                .HasColumnName("pasillo");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.UbicacionesAlmacens)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ubicaciones_almacen_id_almacen");
        });

        modelBuilder.Entity<UnidadesMedidum>(entity =>
        {
            entity.HasKey(e => e.IdUnidadMedida);

            entity.ToTable("unidades_medida");

            entity.HasIndex(e => e.ClaveUnidad, "uq_unidades_medida_clave_unidad").IsUnique();

            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");
            entity.Property(e => e.ClaveSat)
                .HasMaxLength(5)
                .HasColumnName("clave_sat");
            entity.Property(e => e.ClaveUnidad)
                .HasMaxLength(10)
                .HasColumnName("clave_unidad");
            entity.Property(e => e.NombreUnidad)
                .HasMaxLength(40)
                .HasColumnName("nombre_unidad");
            entity.Property(e => e.TipoMagnitud)
                .HasMaxLength(20)
                .HasColumnName("tipo_magnitud");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.CorreoElectronico, "uq_usuarios_correo_electronico").IsUnique();

            entity.HasIndex(e => e.IdEmpleado, "uq_usuarios_id_empleado")
                .IsUnique()
                .HasFilter("([id_empleado] IS NOT NULL)");

            entity.HasIndex(e => e.NombreUsuario, "uq_usuarios_nombre_usuario").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.AlgoritmoHash)
                .HasMaxLength(20)
                .HasDefaultValue("bcrypt")
                .HasColumnName("algoritmo_hash");
            entity.Property(e => e.BloqueadoHasta)
                .HasPrecision(0)
                .HasColumnName("bloqueado_hasta");
            entity.Property(e => e.ContrasenaHash)
                .HasMaxLength(255)
                .HasColumnName("contrasena_hash");
            entity.Property(e => e.CorreoElectronico)
                .HasMaxLength(150)
                .HasColumnName("correo_electronico");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IntentosFallidos).HasColumnName("intentos_fallidos");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .HasColumnName("nombre_usuario");
            entity.Property(e => e.RequiereCambioClave).HasColumnName("requiere_cambio_clave");
            entity.Property(e => e.UltimoAcceso)
                .HasPrecision(0)
                .HasColumnName("ultimo_acceso");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithOne(p => p.Usuario)
                .HasForeignKey<Usuario>(d => d.IdEmpleado)
                .HasConstraintName("FK_usuarios_id_empleado");
        });

        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdRol });

            entity.ToTable("usuario_rol");

            entity.HasIndex(e => e.IdRol, "IX_usuario_rol_id_rol");

            entity.HasIndex(e => e.IdUsuarioAsigno, "IX_usuario_rol_id_usuario_asigno");

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_asignacion");
            entity.Property(e => e.IdUsuarioAsigno).HasColumnName("id_usuario_asigno");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.UsuarioRols)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK_usuario_rol_id_rol");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.UsuarioRolIdUsuarioNavigations)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_usuario_rol_id_usuario");

            entity.HasOne(d => d.IdUsuarioAsignoNavigation).WithMany(p => p.UsuarioRolIdUsuarioAsignoNavigations)
                .HasForeignKey(d => d.IdUsuarioAsigno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_usuario_rol_id_usuario_asigno");
        });

        modelBuilder.Entity<VacacionesEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdVacacion);

            entity.ToTable("vacaciones_empleado");

            entity.HasIndex(e => e.IdEmpleado, "IX_vacaciones_empleado_id_empleado");

            entity.HasIndex(e => e.IdEmpleadoAutoriza, "IX_vacaciones_empleado_id_empleado_autoriza");

            entity.Property(e => e.IdVacacion).HasColumnName("id_vacacion");
            entity.Property(e => e.DiasHabiles).HasColumnName("dias_habiles");
            entity.Property(e => e.Estatus)
                .HasMaxLength(15)
                .HasDefaultValue("solicitada")
                .HasColumnName("estatus");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdEmpleadoAutoriza).HasColumnName("id_empleado_autoriza");
            entity.Property(e => e.Motivo)
                .HasMaxLength(200)
                .HasColumnName("motivo");
            entity.Property(e => e.TipoAusencia)
                .HasMaxLength(15)
                .HasColumnName("tipo_ausencia");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.VacacionesEmpleadoIdEmpleadoNavigations)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_vacaciones_empleado_id_empleado");

            entity.HasOne(d => d.IdEmpleadoAutorizaNavigation).WithMany(p => p.VacacionesEmpleadoIdEmpleadoAutorizaNavigations)
                .HasForeignKey(d => d.IdEmpleadoAutoriza)
                .HasConstraintName("FK_vacaciones_empleado_id_empleado_autoriza");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.IdVehiculo);

            entity.ToTable("vehiculos");

            entity.HasIndex(e => e.IdModelo, "IX_vehiculos_id_modelo");

            entity.HasIndex(e => e.Placas, "uq_vehiculos_placas")
                .IsUnique()
                .HasFilter("([placas] IS NOT NULL)");

            entity.HasIndex(e => e.Vin, "uq_vehiculos_vin").IsUnique();

            entity.Property(e => e.IdVehiculo).HasColumnName("id_vehiculo");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.AnioModelo).HasColumnName("anio_modelo");
            entity.Property(e => e.Color)
                .HasMaxLength(30)
                .HasColumnName("color");
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdModelo).HasColumnName("id_modelo");
            entity.Property(e => e.NumeroMotor)
                .HasMaxLength(25)
                .HasColumnName("numero_motor");
            entity.Property(e => e.Placas)
                .HasMaxLength(10)
                .HasColumnName("placas");
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("vin");

            entity.HasOne(d => d.IdModeloNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdModelo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_vehiculos_id_modelo");
        });

        modelBuilder.Entity<VersionesCotizacion>(entity =>
        {
            entity.HasKey(e => e.IdVersionCotizacion);

            entity.ToTable("versiones_cotizacion");

            entity.HasIndex(e => new { e.IdCotizacion, e.NumeroVersion }, "uq_versiones_cotizacion_ver").IsUnique();

            entity.Property(e => e.IdVersionCotizacion).HasColumnName("id_version_cotizacion");
            entity.Property(e => e.Descuento)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("descuento");
            entity.Property(e => e.FechaVersion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_version");
            entity.Property(e => e.FechaVigencia).HasColumnName("fecha_vigencia");
            entity.Property(e => e.IdCotizacion).HasColumnName("id_cotizacion");
            entity.Property(e => e.ImpuestosTotal)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("impuestos_total");
            entity.Property(e => e.MotivoVersion)
                .HasMaxLength(200)
                .HasColumnName("motivo_version");
            entity.Property(e => e.NumeroVersion).HasColumnName("numero_version");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("total");

            entity.HasOne(d => d.IdCotizacionNavigation).WithMany(p => p.VersionesCotizacions)
                .HasForeignKey(d => d.IdCotizacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_versiones_cotizacion_id_cotizacion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
