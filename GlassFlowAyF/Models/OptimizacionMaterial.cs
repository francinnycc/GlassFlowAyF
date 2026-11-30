using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace GlassFlowAyF.Models;

public class OptimizacionMaterial
{
    public int Id { get; set; }
    public int OrdenProduccionId { get; set; }
    public OrdenProduccion OrdenProduccion { get; set; } = null!;
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    [Range(1, 20000)] public int AnchoLamina { get; set; } = 3000;
    [Range(1, 20000)] public int AltoLamina { get; set; } = 2000;
    [Range(1, 20000)] public int AnchoPieza { get; set; } = 900;
    [Range(1, 20000)] public int AltoPieza { get; set; } = 1000;
    [Range(1, 10000)] public int Cantidad { get; set; } = 6;
    [Range(0, 100)] public int Separacion { get; set; } = 3;
    public bool PermitirGiro { get; set; } = true;
    [Column(TypeName = "decimal(14,2)")][Range(typeof(decimal), "0", "999999999")] public decimal CostoLamina { get; set; }
    public int Laminas { get; set; }
    public int Capacidad { get; set; }
    public bool Girado { get; set; }
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
    [StringLength(450)] public string UsuarioId { get; set; } = "";
    [NotMapped] public decimal AreaUtil => (decimal)AnchoPieza * AltoPieza * Cantidad / 1000000;
    [NotMapped] public decimal AreaTotal => (decimal)AnchoLamina * AltoLamina * Laminas / 1000000;
    [NotMapped] public decimal Sobrante => AreaTotal - AreaUtil;
    [NotMapped] public decimal Desperdicio => AreaTotal > 0 ? 100 * Sobrante / AreaTotal : 0;
    [NotMapped] public decimal CostoTotal => CostoLamina * Laminas;
}
