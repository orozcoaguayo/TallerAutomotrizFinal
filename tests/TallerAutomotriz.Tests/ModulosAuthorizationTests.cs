using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TallerAutomotriz.Tests;

/// <summary>
/// Comprueba que los módulos nuevos heredan la autenticación existente.
/// No se envían credenciales ni se consulta la base de datos.
/// </summary>
public sealed class ModulosAuthorizationTests : IClassFixture<ApiTestFixture>
{
    private readonly ApiTestFixture _fixture;

    public ModulosAuthorizationTests(ApiTestFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task LecturaDeModulosSinSesionDevuelve401()
    {
        using var client = _fixture.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/clientes")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/vehiculos")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/citas")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/recepciones")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/ordenes")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/empleados")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/diagnosticos")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/cotizaciones")).StatusCode);
    }
}
