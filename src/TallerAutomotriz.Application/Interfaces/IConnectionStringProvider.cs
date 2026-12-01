namespace TallerAutomotriz.Application.Interfaces;

/// <summary>
/// Proporciona la cadena de conexión vigente a los DbContext recién creados.
/// </summary>
public interface IConnectionStringProvider
{
    string GetCurrentConnectionString();
}