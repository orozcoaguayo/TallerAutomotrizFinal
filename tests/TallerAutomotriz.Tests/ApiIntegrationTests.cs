using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Tests;

public sealed class ApiIntegrationTests : IClassFixture<ApiTestFixture>
{
    private readonly ApiTestFixture _fixture;

    public ApiIntegrationTests(ApiTestFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Api_Inicia_Y_Swagger_Responde()
    {
        var swagger = await _fixture.Client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, swagger.StatusCode);
        var json = await swagger.Content.ReadAsStringAsync();
        Assert.Contains("TallerAutomotriz API", json);

        var root = await _fixture.Client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, root.StatusCode);
        Assert.Contains("Iniciar sesión", await root.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Swagger_Documenta_Modulos_De_Clientes_Y_Vehiculos()
    {
        var json = await _fixture.Client.GetStringAsync("/swagger/v1/swagger.json");

        Assert.Contains("\"/api/clientes\"", json);
        Assert.Contains("\"/api/vehiculos\"", json);
        Assert.Contains("/api/clientes/{id}/contactos", json);
        Assert.Contains("/api/vehiculos/{id}/kilometraje", json);
    }

    [Fact]
    public async Task Token_Csrf_Se_Emite_Para_La_Sesion_Autenticada()
    {
        var response = await _fixture.Client.GetAsync("/api/auth/csrf");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("requestToken").GetString()));
    }

    [Fact]
    public async Task Usuario_Sin_Permisos_No_Puede_Cambiar_Conexion()
    {
        var anonymous = _fixture.Factory.CreateClient();
        var response = await anonymous.PutAsJsonAsync("/api/system/database/save", new
        {
            server = "localhost",
            instance = "SQLEXPRESS01",
            database = "TallerAutomotrizDB",
            authenticationType = "Windows",
            encrypt = false,
            trustServerCertificate = true
        });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Prueba_De_Conexion_Real_Detecta_100_Tablas()
    {
        var response = await _fixture.Client.PostAsJsonAsync("/api/system/database/test", new
        {
            server = ApiTestFixture.SqlServer,
            instance = ApiTestFixture.SqlInstance,
            database = ApiTestFixture.Database,
            authenticationType = "Windows",
            encrypt = false,
            trustServerCertificate = true
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ConnectionTestResultDto>();
        Assert.NotNull(result);
        Assert.True(result!.Success, result.Message);
        Assert.Equal(100, result.TableCount);
        Assert.Equal(ApiTestFixture.Database, result.DatabaseName);
    }

    [Fact]
    public async Task EfCore_Consulta_Base_Existente_Y_Reconoce_Modelo()
    {
        using var scope = _fixture.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TallerAutomotrizDbContext>();

        Assert.True(await context.Database.CanConnectAsync());
        Assert.Equal(100, context.Model.GetEntityTypes().Count());
        Assert.Equal(198, context.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()).Count());

        var tables = await context.Database
            .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.tables WHERE is_ms_shipped = 0")
            .SingleAsync();
        Assert.Equal(100, tables);
    }

    [Fact]
    public async Task Configuracion_Se_Guarda_Cifrada_Y_Se_Puede_Restaurar()
    {
        const string secret = "SuperSecreto123!";

        var save = await _fixture.Client.PutAsJsonAsync("/api/system/database/save", new
        {
            server = "sqlserver-prueba",
            instance = "INSTANCIA",
            database = ApiTestFixture.TestDatabase,
            authenticationType = "SqlServer",
            username = "admin_sql",
            password = secret,
            encrypt = true,
            trustServerCertificate = true
        });
        Assert.Equal(HttpStatusCode.OK, save.StatusCode);

        var storedBytes = await File.ReadAllBytesAsync(
            Path.Combine(_fixture.TempRoot, "database-connection.json"));
        var storedText = System.Text.Encoding.UTF8.GetString(storedBytes);
        Assert.DoesNotContain(secret, storedText);
        Assert.DoesNotContain("admin_sql", storedText);

        var get = await _fixture.Client.GetFromJsonWithEnumsAsync<DatabaseConnectionDto>("/api/system/database");
        Assert.NotNull(get);
        Assert.Equal("admin_sql", get!.Username);
        Assert.True(get.PasswordConfigured);
        var raw = await _fixture.Client.GetStringAsync("/api/system/database");
        Assert.DoesNotContain("\"password\"", raw, StringComparison.OrdinalIgnoreCase);

        await _fixture.Client.PutAsJsonAsync("/api/system/database/save", new
        {
            server = "otro-servidor",
            instance = "",
            database = "TallerAutomotrizDB",
            authenticationType = "Windows",
            encrypt = false,
            trustServerCertificate = true
        });

        var restore = await _fixture.Client.PostAsync("/api/system/database/restore", content: null);
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
        var restored = await _fixture.Client.GetFromJsonWithEnumsAsync<DatabaseConnectionDto>("/api/system/database");
        Assert.Equal("sqlserver-prueba", restored!.Server);
        Assert.Equal("INSTANCIA", restored.Instance);
    }

    [Fact]
    public async Task Validacion_Rechaza_Parametros_Incompletos()
    {
        var response = await _fixture.Client.PostAsJsonAsync("/api/system/database/test", new
        {
            server = "",
            instance = "",
            database = "",
            authenticationType = "SqlServer",
            username = "",
            password = "",
            encrypt = false,
            trustServerCertificate = true
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        Assert.True(document.RootElement.GetProperty("errors").GetArrayLength() >= 4);
    }

    [Fact]
    public async Task Configuracion_Inicial_Esta_Disponible_Y_SinErrores()
    {
        var config = await _fixture.Client.GetFromJsonWithEnumsAsync<DatabaseConnectionDto>("/api/system/database");
        Assert.NotNull(config);
        Assert.Equal(ApiTestFixture.TestDatabase, config!.Database);
        Assert.True(Directory.Exists(Path.Combine(_fixture.TempRoot, "keys")));
    }
}
