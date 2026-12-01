using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Domain.Entities;

namespace TallerAutomotriz.Infrastructure.Persistence;

public partial class TallerAutomotrizDbContext
{
    /// <summary>
    /// Ajustes al modelo generado sin alterar el esquema de la base de datos.
    /// El índice UQ_historial_propietarios_vigente es filtrado (fecha_fin IS NULL),
    /// por lo que no implica una relación 1:1: el historial puede tener varias filas.
    /// </summary>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Se retiran las navegaciones del scaffold antes de recrear la relación.
        modelBuilder.Entity<HistorialPropietario>().Ignore(h => h.IdVehiculoNavigation);
        modelBuilder.Entity<Vehiculo>().Ignore(v => v.HistorialPropietario);

        modelBuilder.Entity<HistorialPropietario>()
            .HasOne<Vehiculo>()
            .WithMany(v => v.HistorialPropietarios)
            .HasForeignKey(h => h.IdVehiculo)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_historial_propietarios_id_vehiculo");
    }
}
