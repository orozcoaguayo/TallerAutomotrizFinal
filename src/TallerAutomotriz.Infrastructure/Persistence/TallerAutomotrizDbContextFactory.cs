using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TallerAutomotriz.Infrastructure.Persistence;

/// <summary>
/// Fábrica exclusiva de diseño (EF Tools). La API en ejecución usa la configuración protegida.
/// Esta fábrica no crea ni modifica la base de datos.
/// </summary>
public sealed class TallerAutomotrizDbContextFactory : IDesignTimeDbContextFactory<TallerAutomotrizDbContext>
{
    public TallerAutomotrizDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("TALLER_DESIGN_TIME_CONNECTION")
            ?? "Server=localhost\\SQLEXPRESS01;Database=TallerAutomotrizDB;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Connect Timeout=15;";

        var options = new DbContextOptionsBuilder<TallerAutomotrizDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TallerAutomotrizDbContext(options);
    }
}