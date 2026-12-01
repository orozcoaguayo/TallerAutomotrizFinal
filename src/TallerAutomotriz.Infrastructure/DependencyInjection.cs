using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Infrastructure.Options;
using TallerAutomotriz.Infrastructure.Persistence;
using TallerAutomotriz.Infrastructure.Security;
using TallerAutomotriz.Infrastructure.Services;

namespace TallerAutomotriz.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTallerAutomotrizInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        services.Configure<TallerAutomotrizOptions>(
            configuration.GetSection(TallerAutomotrizOptions.SectionName));

        var bootstrap = configuration.GetSection(TallerAutomotrizOptions.SectionName)
            .Get<TallerAutomotrizOptions>() ?? new TallerAutomotrizOptions();

        var keysDirectory = bootstrap.Resolve(bootstrap.DataProtectionKeysDirectory, contentRootPath);
        Directory.CreateDirectory(keysDirectory);

        var dataProtection = services.AddDataProtection()
            .SetApplicationName("TallerAutomotriz.API")
            .PersistKeysToFileSystem(new DirectoryInfo(keysDirectory));

        if (OperatingSystem.IsWindows())
        {
            dataProtection.ProtectKeysWithDpapi();
        }

        services.AddSingleton<IDatabaseConnectionValidator, DatabaseConnectionValidator>();
        services.AddSingleton<DatabaseConfigurationService>(sp => new DatabaseConfigurationService(
            sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<TallerAutomotrizOptions>>(),
            sp.GetRequiredService<IDataProtectionProvider>(),
            sp.GetRequiredService<IDatabaseConnectionValidator>(),
            contentRootPath));
        services.AddSingleton<IDatabaseConfigurationService>(sp => sp.GetRequiredService<DatabaseConfigurationService>());
        services.AddSingleton<IConnectionStringProvider>(sp => sp.GetRequiredService<DatabaseConfigurationService>());
        services.AddScoped<IDatabaseConnectionService, DatabaseConnectionService>();
        services.AddSingleton<IAdminAccountService>(sp => new AdminAccountService(
            sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<TallerAutomotrizOptions>>(),
            sp.GetRequiredService<IDataProtectionProvider>(),
            contentRootPath));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISeguridadService, SeguridadService>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        // Módulos funcionales: usan DbContext por petición, por eso son Scoped.
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IVehiculoService, VehiculoService>();
        services.AddScoped<ICitaService, CitaService>();
        services.AddScoped<IRecepcionService, RecepcionService>();
        services.AddScoped<IOrdenService, OrdenService>();
        services.AddScoped<IEmpleadoService, EmpleadoService>();
        services.AddScoped<IDiagnosticoService, DiagnosticoService>();
        services.AddScoped<ICotizacionService, CotizacionService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReparacionService, ReparacionService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IComprasService, ComprasService>();
        services.AddScoped<IFinanzasService, FinanzasService>();
        services.AddScoped<IGarantiaService, GarantiaService>();
        services.AddScoped<IReportesNotificacionesService, ReportesNotificacionesService>();

        services.AddDbContext<TallerAutomotrizDbContext>((sp, options) =>
        {
            var provider = sp.GetRequiredService<IConnectionStringProvider>();
            options.UseSqlServer(
                provider.GetCurrentConnectionString(),
                sql => sql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(2), null));
        });

        return services;
    }
}