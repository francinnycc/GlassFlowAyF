namespace GlassFlowAyF.Models.ViewModels;

public class VentasFiltroViewModel
{
    public string Periodo { get; set; } = "mensual";
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public string? Cliente { get; set; }
    public int? ProductoId { get; set; }
    public string? Estado { get; set; }
}
public record VentaFila(int Id, string Orden, string Cliente, string Producto, int Cantidad, string Estado, DateTime Compra, DateTime? Pago, string Factura, DateTime? Emision, decimal Total, decimal TotalFactura, bool FacturaEmitida);
public record VentaPunto(string Etiqueta, decimal Facturado, decimal Cobrado);
public record VentaProducto(string Nombre, int Cantidad, decimal Ingreso);
public class VentasDashboardViewModel
{
    public VentasFiltroViewModel Filtro { get; set; } = new();
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<VentaFila> Filas { get; set; } = new();
    public List<VentaPunto> Serie { get; set; } = new();
    public List<VentaProducto> Ranking { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
    public List<string> Estados { get; set; } = new();
    public decimal Facturado { get; set; }
    public decimal Cobrado { get; set; }
    public decimal Pendiente { get; set; }
    public int Ventas { get; set; }
}
