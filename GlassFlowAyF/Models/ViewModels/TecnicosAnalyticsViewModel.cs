namespace GlassFlowAyF.Models.ViewModels;

public class TecnicosAnalyticsViewModel
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public string? TecnicoId { get; set; }
    public string? Estado { get; set; }
    public List<TrabajoInstalacion> Trabajos { get; set; } = new();
    public List<ApplicationUser> Tecnicos { get; set; } = new();
    public List<string> Estados { get; set; } = new();
    public int Finalizadas => Trabajos.Count(t => t.Estado == "Finalizada");
    public int Canceladas => Trabajos.Count(t => t.Estado == "Cancelada");
    public int Pendientes => Trabajos.Count - Finalizadas - Canceladas;
    public decimal Tasa => Trabajos.Count - Canceladas == 0 ? 0 : 100m * Finalizadas / (Trabajos.Count - Canceladas);
    public static int Pasos(TrabajoInstalacion t) => new[] { t.MedidasConfirmadas, t.MaterialListo, t.InstalacionIniciada, t.InstalacionRealizada, t.RevisionAcabados, t.LimpiezaFinal }.Count(x => x);
    public static double? HorasRevision(TrabajoInstalacion t) => t.FechaSolicitudCierre.HasValue && t.FechaAprobacionCierre.HasValue && t.FechaAprobacionCierre.Value >= t.FechaSolicitudCierre.Value ? (t.FechaAprobacionCierre.Value - t.FechaSolicitudCierre.Value).TotalHours : null;
    public double? PromedioRevision => Trabajos.Select(HorasRevision).Average();
}
