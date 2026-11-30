using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace GlassFlowAyF.Models;

public class EgresoFinanciero
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Concepto { get; set; } = "";
    [Required, StringLength(50)] public string Categoria { get; set; } = "";
    [Column(TypeName = "decimal(12,2)"), Range(typeof(decimal), "0.01", "9999999999.99")] public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    [StringLength(255)] public string? Referencia { get; set; }
    public byte[]? Comprobante { get; set; }
    public string UsuarioId { get; set; } = "";
    public DateTime Registrado { get; set; }
}
public class CierreFinanciero
{
    public int Id { get; set; }
    public string Tipo { get; set; } = "";
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Ingresos { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Egresos { get; set; }
    public string UsuarioId { get; set; } = "";
    public DateTime Registrado { get; set; }
}
public class FinanzasPanel
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<Compra> Pagos { get; set; } = new();
    public List<EgresoFinanciero> Gastos { get; set; } = new();
    public List<CierreFinanciero> Cierres { get; set; } = new();
    public decimal Pendiente { get; set; }
    public decimal Ingresos => Pagos.Sum(x => x.Total);
    public decimal Egresos => Gastos.Sum(x => x.Monto);
    public decimal Balance => Ingresos - Egresos;
}
