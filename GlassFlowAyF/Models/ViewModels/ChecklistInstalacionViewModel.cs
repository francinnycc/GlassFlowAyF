using GlassFlowAyF.Models;

namespace GlassFlowAyF.ViewModels
{
    /// <summary>Datos de la pantalla de lista de verificación del instalador (Módulo 19).</summary>
    public class ChecklistInstalacionViewModel
    {
        public int Id { get; set; }

        // Solo de lectura (se vuelven a cargar desde la base de datos al guardar).
        public string? Cliente { get; set; }
        public string? Producto { get; set; }
        public string? Estado { get; set; }
        public bool CierreAprobado { get; set; }

        public string? Observaciones { get; set; }

        public List<EtapaChecklistItem> Etapas { get; set; } = new();

        public List<InstalacionEvidencia> Evidencias { get; set; } = new();
    }

    public class EtapaChecklistItem
    {
        public string? Clave { get; set; }
        public string? Titulo { get; set; }
        public string? Estado { get; set; }
    }

    /// <summary>Datos de la pantalla de análisis de materiales (Módulo 22).</summary>
    public class OptimizacionDetalleViewModel
    {
        public SolicitudCotizacion Solicitud { get; set; } = null!;
        public AnalisisMaterial? Analisis { get; set; }

        /// <summary>Datos que faltan en la solicitud para poder calcular.</summary>
        public List<string> Faltantes { get; set; } = new();

        /// <summary>Verdadero si las medidas de la solicitud cambiaron después del último cálculo.</summary>
        public bool Desactualizado { get; set; }

        public List<string> Recomendaciones { get; set; } = new();
    }
}
