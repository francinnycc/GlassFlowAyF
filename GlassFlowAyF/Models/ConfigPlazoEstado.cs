using System.ComponentModel.DataAnnotations;

namespace GlassFlowAyF.Models
{
    /// <summary>
    /// Tiempo máximo permitido en cada estado del proyecto. Lo administra el administrador.
    /// </summary>
    public class ConfigPlazoEstado
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40)]
        public string Estado { get; set; } = string.Empty;

        [Range(1, 8760)]
        public int HorasMaximas { get; set; } = 48;

        public bool Activo { get; set; } = true;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [StringLength(120)]
        public string? ActualizadoPor { get; set; }
    }
}
