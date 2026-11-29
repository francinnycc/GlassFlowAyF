using System.ComponentModel.DataAnnotations;
namespace GlassFlowAyF.Models;

public class SesionRA
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int SolicitudCotizacionId { get; set; }
    public SolicitudCotizacion? SolicitudCotizacion { get; set; }
    public int PropuestaVisualId { get; set; }
    public PropuestaVisual? PropuestaVisual { get; set; }
    [MaxLength(450)] public string UsuarioId { get; set; } = "";
    public ApplicationUser? Usuario { get; set; }
    public DateTime InicioUtc { get; set; } = DateTime.UtcNow;
    public DateTime UltimaActividadUtc { get; set; } = DateTime.UtcNow;
    public DateTime? FinUtc { get; set; }
    [MaxLength(20)] public string Estado { get; set; } = "Activa";
    [MaxLength(120)] public string? Variante { get; set; }
}
