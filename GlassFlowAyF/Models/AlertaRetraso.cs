using System.ComponentModel.DataAnnotations;

namespace GlassFlowAyF.Models
{
    /// <summary>
    /// Alerta generada cuando un proyecto supera el tiempo máximo configurado para su estado.
    /// </summary>
    public class AlertaRetraso
    {
        public int Id { get; set; }

        [Required]
        public int SolicitudCotizacionId { get; set; }

        public SolicitudCotizacion? SolicitudCotizacion { get; set; }

        [Required]
        [StringLength(40)]
        public string Estado { get; set; } = string.Empty;

        public DateTime FechaInicioEstado { get; set; }

        public int HorasMaximas { get; set; }

        public int HorasTranscurridas { get; set; }

        public DateTime FechaDeteccion { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string EstadoAlerta { get; set; } = "Activa";

        public DateTime? FechaResolucion { get; set; }

        [StringLength(120)]
        public string? ResueltaPor { get; set; }
    }
}
