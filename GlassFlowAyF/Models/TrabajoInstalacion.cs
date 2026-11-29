using System.ComponentModel.DataAnnotations;

namespace GlassFlowAyF.Models
{
    public class TrabajoInstalacion
    {
        public int Id { get; set; }

        public int? CompraId { get; set; }

        public Compra? Compra { get; set; }

        public int? SolicitudCotizacionId { get; set; }

        public SolicitudCotizacion? SolicitudCotizacion { get; set; }

        [Required]
        [StringLength(120)]
        public string Cliente { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Producto { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Direccion { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Fecha de instalación")]
        public DateTime FechaInstalacion { get; set; }

        [Display(Name = "Instalador")]
        public string? InstaladorId { get; set; }

        public ApplicationUser? Instalador { get; set; }

        [StringLength(40)]
        public string Estado { get; set; } = "Programada";

        [Display(Name = "Medidas confirmadas")]
        public bool MedidasConfirmadas { get; set; }

        [Display(Name = "Material recibido")]
        public bool MaterialListo { get; set; }

        [Display(Name = "Instalación iniciada")]
        public bool InstalacionIniciada { get; set; }

        [Display(Name = "Instalación realizada")]
        public bool InstalacionRealizada { get; set; }

        [Display(Name = "Revisión de acabados")]
        public bool RevisionAcabados { get; set; }

        [Display(Name = "Limpieza final")]
        public bool LimpiezaFinal { get; set; }

        [StringLength(1000)]
        public string? Observaciones { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        // =====================================================
        // SPRINT 4 - MÓDULO 19 (campos nuevos)
        // =====================================================

        /// <summary>Verdadero cuando el administrador aprobó el cierre (HU-019-05).</summary>
        [Display(Name = "Cierre aprobado")]
        public bool CierreAprobado { get; set; }

        [Display(Name = "Fecha de aprobación del cierre")]
        public DateTime? FechaCierreAprobado { get; set; }

        [StringLength(120)]
        [Display(Name = "Cierre aprobado por")]
        public string? CierreAprobadoPor { get; set; }

        /// <summary>Estado de cada etapa de la lista de verificación (HU-019-02).</summary>
        public ICollection<InstalacionEtapa> Etapas { get; set; }
            = new List<InstalacionEtapa>();

        /// <summary>Fotografías finales cargadas por el instalador (HU-019-03).</summary>
        public ICollection<InstalacionEvidencia> Evidencias { get; set; }
            = new List<InstalacionEvidencia>();
    }
}
