using GlassFlowAyF.Models;

namespace GlassFlowAyF.ViewModels
{
    public class MaterialEstimadoViewModel
    {
        public string Material { get; set; } = string.Empty;
        public string Cantidad { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Unidad { get; set; } = string.Empty;
    }

    public class ResumenProyectoViewModel
    {
        public int SolicitudId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; }
        public bool SinDatos { get; set; }
        public string? Motivo { get; set; }
        public bool Calculado { get; set; }
        public bool Desactualizado { get; set; }
        public IReadOnlyList<MaterialEstimadoViewModel> Materiales { get; set; } =
            Array.Empty<MaterialEstimadoViewModel>();

        public decimal AreaNetaM2 { get; set; }
        public int LaminasNecesarias { get; set; }
        public int BarrasPerfil { get; set; }
        public decimal PorcentajeDesperdicio { get; set; }
        public decimal? PesoEstimadoKg { get; set; }
    }

    public class ResumenConsumoViewModel
    {
        public IReadOnlyList<ResumenProyectoViewModel> Proyectos { get; set; } =
            Array.Empty<ResumenProyectoViewModel>();
        public bool TieneProyectos { get; set; }
    }

    public class ReporteOptimizacionViewModel
    {
        public SolicitudCotizacion Solicitud { get; set; } = new();
        public AnalisisMaterial Analisis { get; set; } = new();
        public IReadOnlyList<MaterialEstimadoViewModel> Materiales { get; set; } =
            Array.Empty<MaterialEstimadoViewModel>();
        public IReadOnlyList<string> Recomendaciones { get; set; } = Array.Empty<string>();
    }
}
