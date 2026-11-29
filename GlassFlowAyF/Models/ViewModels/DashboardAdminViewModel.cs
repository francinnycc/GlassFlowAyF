using GlassFlowAyF.Models;

namespace GlassFlowAyF.ViewModels
{
    public class DashboardConteoViewModel
    {
        public string Etiqueta { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }


    public class DashboardAdminViewModel
    {
        public decimal TotalVentas { get; set; }
        public decimal VentasDelMes { get; set; }
        public decimal VentasMesAnterior { get; set; }
        public decimal IngresosFacturados { get; set; }

        public int TotalSolicitudes { get; set; }
        public int SolicitudesPendientes { get; set; }
        public int PedidosPendientesPago { get; set; }
        public int FacturasEmitidas { get; set; }
        public int VisitasProgramadas { get; set; }
        public int InstalacionesActivas { get; set; }

        public IReadOnlyList<string> Meses { get; set; } =
            Array.Empty<string>();

        public IReadOnlyList<decimal> VentasPorMes { get; set; } =
            Array.Empty<decimal>();

        public IReadOnlyList<decimal> IngresosPorMes { get; set; } =
            Array.Empty<decimal>();

        public IReadOnlyList<DashboardConteoViewModel> SolicitudesPorEstado { get; set; } =
            Array.Empty<DashboardConteoViewModel>();

        public IReadOnlyList<ResumenMetodoPagoViewModel> IngresosPorMetodoPago { get; set; } =
            Array.Empty<ResumenMetodoPagoViewModel>();

        public IReadOnlyList<SolicitudCotizacion> SolicitudesRecientes { get; set; } =
            Array.Empty<SolicitudCotizacion>();
    }
}
