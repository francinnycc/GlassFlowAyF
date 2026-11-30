using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace GlassFlowAyF.Models;

public class MovimientoInventario
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    [Required, StringLength(20)] public string Unidad { get; set; } = "";
    [Required, StringLength(10)] public string Tipo { get; set; } = "";
    [Column(TypeName = "decimal(12,2)")] public decimal Cantidad { get; set; }
    [Required, StringLength(200)] public string Referencia { get; set; } = "";
    [Required, StringLength(450)] public string UsuarioId { get; set; } = "";
    public DateTime Fecha { get; set; }
}
public record ExistenciaGerencial(int MaterialId, string Material, string Unidad, decimal Entradas, decimal Salidas) { public decimal Saldo => Entradas - Salidas; }
public class GerenciaPanel
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public decimal Ingresos { get; set; }
    public decimal Egresos { get; set; }
    public decimal Pendiente { get; set; }
    public decimal Facturado { get; set; }
    public int Pagadas { get; set; }
    public int Instalaciones { get; set; }
    public int Finalizadas { get; set; }
    public List<Material> Materiales { get; set; } = new();
    public List<ExistenciaGerencial> Existencias { get; set; } = new();
    public List<MovimientoInventario> Movimientos { get; set; } = new();
    public List<OrdenProduccion> Produccion { get; set; } = new();
    public List<TrabajoInstalacion> Trabajos { get; set; } = new();
    public List<OrdenProduccionMaterial> Requerimientos { get; set; } = new();
    public List<OptimizacionMaterial> Estimaciones { get; set; } = new();
}
