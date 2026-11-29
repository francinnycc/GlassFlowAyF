using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlassFlowAyF.Models
{
    /// <summary>
    /// Resultado del cálculo de materiales de una solicitud (Módulo 22).
    /// Hay UNA fila por solicitud: un nuevo cálculo reemplaza la anterior (HU-022-02, esc. 3).
    /// Quien haga HU-022-04/05 (resumen y reporte) lee esta tabla.
    /// </summary>
    public class AnalisisMaterial
    {
        public int Id { get; set; }

        [Required]
        public int SolicitudCotizacionId { get; set; }

        public SolicitudCotizacion? SolicitudCotizacion { get; set; }

        public DateTime FechaCalculo { get; set; } = DateTime.Now;

        [StringLength(120)]
        public string? CalculadoPor { get; set; }

        // ---------- Datos de entrada (ya convertidos a metros) ----------
        [Column(TypeName = "decimal(10,3)")] public decimal AnchoPiezaM { get; set; }
        [Column(TypeName = "decimal(10,3)")] public decimal AltoPiezaM { get; set; }
        public int Cantidad { get; set; }
        [Column(TypeName = "decimal(8,2)")] public decimal? GrosorMm { get; set; }

        // ---------- Vidrio ----------
        [Column(TypeName = "decimal(12,3)")] public decimal AreaNetaM2 { get; set; }
        [Column(TypeName = "decimal(8,2)")] public decimal LaminaLargoM { get; set; }
        [Column(TypeName = "decimal(8,2)")] public decimal LaminaAnchoM { get; set; }

        /// <summary>Lado de la pieza que queda sobre el largo de la lámina (orientación elegida).</summary>
        [Column(TypeName = "decimal(10,3)")] public decimal PiezaSobreLargoM { get; set; }
        /// <summary>Lado de la pieza que queda sobre el ancho de la lámina.</summary>
        [Column(TypeName = "decimal(10,3)")] public decimal PiezaSobreAnchoM { get; set; }

        public int ColumnasPorLamina { get; set; }
        public int FilasPorLamina { get; set; }
        public int PiezasPorLamina { get; set; }
        public int LaminasNecesarias { get; set; }

        [Column(TypeName = "decimal(12,3)")] public decimal AreaConsumidaM2 { get; set; }
        [Column(TypeName = "decimal(12,3)")] public decimal RetazoReutilizableM2 { get; set; }
        [Column(TypeName = "decimal(12,3)")] public decimal DesperdicioM2 { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal PorcentajeDesperdicio { get; set; }

        [Column(TypeName = "decimal(12,2)")] public decimal? PesoEstimadoKg { get; set; }

        // ---------- Perfil de aluminio ----------
        [Column(TypeName = "decimal(12,2)")] public decimal PerimetroTotalM { get; set; }
        public int BarrasPerfil { get; set; }
        [Column(TypeName = "decimal(12,2)")] public decimal SobrantePerfilM { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal PorcentajeDesperdicioPerfil { get; set; }

        // ---------- Textos ----------
        [StringLength(500)]
        public string? Advertencias { get; set; }

        /// <summary>Recomendaciones de optimización, una por línea (HU-022-03).</summary>
        [StringLength(3000)]
        public string? Recomendaciones { get; set; }

        public DateTime? FechaRecomendaciones { get; set; }
    }
}
