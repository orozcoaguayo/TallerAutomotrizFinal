using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Services;

namespace TallerAutomotriz.Tests;

/// <summary>
/// Pruebas puras de validación: no crean contexto ni conectan con la base de datos real.
/// </summary>
public sealed class ModuloValidatorsTests
{
    [Fact]
    public void ClienteValidator_AceptaDatosValidos()
    {
        var result = ClienteValidator.ValidateSave(new ClienteSaveRequest
        {
            TipoPersona = "fisica",
            NombreRazonSocial = "Juan Pérez",
            Rfc = "RFC010101ABC",
            LimiteCredito = 1500
        });

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ClienteValidator_RechazaTipoRfcYLimiteInvalidos()
    {
        var result = ClienteValidator.ValidateSave(new ClienteSaveRequest
        {
            TipoPersona = "juridica",
            NombreRazonSocial = "   ",
            Rfc = "ABC",
            LimiteCredito = -1
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("TipoPersona"));
        Assert.Contains(result.Errors, e => e.Contains("NombreRazonSocial"));
        Assert.Contains(result.Errors, e => e.Contains("Rfc"));
        Assert.Contains(result.Errors, e => e.Contains("LimiteCredito"));
    }

    [Fact]
    public void ClienteValidator_ValidaCorreoYCodigoPostal()
    {
        var contacto = ClienteValidator.ValidateContacto(new ContactoClienteSaveRequest
        {
            TipoContacto = "correo",
            ValorContacto = "no-es-un-correo"
        });
        Assert.Contains(contacto.Errors, e => e.Contains("correo válido"));

        var direccion = ClienteValidator.ValidateDireccion(new DireccionClienteSaveRequest
        {
            TipoDireccion = "fiscal",
            Calle = "Principal",
            NumeroExterior = "1",
            Colonia = "Centro",
            CodigoPostal = "1234",
            Municipio = "Monterrey",
            Estado = "Nuevo León"
        });
        Assert.Contains(direccion.Errors, e => e.Contains("CodigoPostal"));
    }

    [Fact]
    public void VehiculoValidator_RechazaVinConLetrasProhibidas()
    {
        var result = VehiculoValidator.ValidateSave(new VehiculoSaveRequest
        {
            IdModelo = 1,
            Vin = "1HGCM82633A004IOQ",
            AnioModelo = 2024,
            Color = "Rojo"
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("I, O ni Q"));
    }

    [Fact]
    public void VehiculoValidator_ValidaHistorialKilometrajeYDocumento()
    {
        var propietario = VehiculoValidator.ValidateCambioPropietario(new CambioPropietarioRequest
        {
            IdCliente = 1,
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            MotivoCambio = "compra"
        });
        Assert.Contains(propietario.Errors, e => e.Contains("FechaInicio no puede ser futura"));

        var kilometraje = VehiculoValidator.ValidateKilometraje(new KilometrajeSaveRequest
        {
            Kilometraje = -5,
            FechaLectura = DateTime.UtcNow,
            Fuente = "manual"
        });
        Assert.Contains(kilometraje.Errors, e => e.Contains("Kilometraje no puede ser negativo"));

        var documento = VehiculoValidator.ValidateDocumento(new DocumentoVehiculoSaveRequest
        {
            IdUsuarioRegistro = 0,
            TipoDocumento = "tarjeta_circulacion",
            ArchivoUrl = "/documentos/tarjeta.pdf"
        });
        Assert.Contains(documento.Errors, e => e.Contains("IdUsuarioRegistro"));
    }
}
