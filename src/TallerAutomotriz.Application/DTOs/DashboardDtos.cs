namespace TallerAutomotriz.Application.DTOs;

public sealed class DashboardDto
{
    public DateTime Fecha { get; set; }
    public int TotalClientes { get; set; }
    public int TotalVehiculos { get; set; }
    public int CitasHoy { get; set; }
    public int CitasPendientes { get; set; }
    public int OrdenesActivas { get; set; }
    public int ReparacionesEnProceso { get; set; }
    public int VehiculosEntregados { get; set; }
    public decimal InventarioDisponible { get; set; }
    public int ProductosBajos { get; set; }
    public decimal IngresosRegistrados { get; set; }
    public int GarantiasVigentes { get; set; }
    public int ComprasPendientes { get; set; }
    public int RecordatoriosPendientes { get; set; }
}
