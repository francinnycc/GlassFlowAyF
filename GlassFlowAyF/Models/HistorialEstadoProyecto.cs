using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlassFlowAyF.Models
{
    /// <summary>
    /// Trazabilidad de los cambios de estado de un proyecto (solicitud de cotización).
    /// Cada fila se genera automáticamente cuando cambia SolicitudCotizacion.Estado.
    /// </summary>
    public class HistorialEstadoProyecto
    {
        public int Id { get; set; }

        [Required]
        public int SolicitudCotizacionId { get; set; }

        public SolicitudCotizacion? SolicitudCotizacion { get; set; }

        [StringLength(40)]
        public string? EstadoAnterior { get; set; }

        [Required]
        [StringLength(40)]
        public string EstadoNuevo { get; set; } = string.Empty;

        public DateTime FechaCambio { get; set; } = DateTime.Now;

        [StringLength(120)]
        public string? Usuario { get; set; }

        [StringLength(120)]
        public string? Origen { get; set; }
    }
}
