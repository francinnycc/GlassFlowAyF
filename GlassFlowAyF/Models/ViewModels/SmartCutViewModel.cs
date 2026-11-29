using System.ComponentModel.DataAnnotations;
namespace GlassFlowAyF.Models;

public class SmartCutViewModel
{
    [Range(1, int.MaxValue)] public int MaterialId { get; set; }
    [Range(1, 20000)] public int AnchoLamina { get; set; } = 3000;
    [Range(1, 20000)] public int AltoLamina { get; set; } = 2000;
    [Range(1, 20000)] public int AnchoPieza { get; set; } = 900;
    [Range(1, 20000)] public int AltoPieza { get; set; } = 1000;
    [Range(1, 10000)] public int Cantidad { get; set; } = 6;
    [Range(0, 100)] public int Separacion { get; set; } = 3;
    public bool PermitirGiro { get; set; } = true;
    [Range(typeof(decimal), "0", "999999999")] public decimal CostoLamina { get; set; }
}
