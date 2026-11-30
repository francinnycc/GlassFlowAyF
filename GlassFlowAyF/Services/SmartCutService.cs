using GlassFlowAyF.Models;
namespace GlassFlowAyF.Services;

public static class SmartCutService
{
    public static bool Calcular(OptimizacionMaterial m)
    {
        int Cap(int w, int h) => ((m.AnchoLamina + m.Separacion) / (w + m.Separacion)) * ((m.AltoLamina + m.Separacion) / (h + m.Separacion));
        var a = Cap(m.AnchoPieza, m.AltoPieza); var b = m.PermitirGiro ? Cap(m.AltoPieza, m.AnchoPieza) : 0;
        m.Girado = b > a; m.Capacidad = Math.Max(a, b);
        if (m.Capacidad == 0) return false;
        m.Laminas = (m.Cantidad + m.Capacidad - 1) / m.Capacidad; return true;
    }
}
