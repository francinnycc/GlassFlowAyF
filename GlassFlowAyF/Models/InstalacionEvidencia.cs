using System.ComponentModel.DataAnnotations;

namespace GlassFlowAyF.Models
{
    /// <summary>Fotografía final de una instalación (HU-019-03 / HU-019-04).</summary>
    public class InstalacionEvidencia
    {
        public int Id { get; set; }

        [Required]
        public int TrabajoInstalacionId { get; set; }

        public TrabajoInstalacion? TrabajoInstalacion { get; set; }

        [Required]
        [StringLength(500)]
        public string RutaArchivo { get; set; } = string.Empty;

        [StringLength(255)]
        public string? NombreOriginal { get; set; }

        [StringLength(100)]
        public string? TipoContenido { get; set; }

        [StringLength(120)]
        public string? CargadaPor { get; set; }

        public DateTime FechaCarga { get; set; } = DateTime.Now;
    }
}
