namespace GlassFlowAyF.ViewModels
{
    public class ResumenEstadoVentasViewModel
    {
        public string Estado { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }


    public class ResumenMetodoPagoViewModel
    {
        public string MetodoPago { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public decimal Participacion { get; set; }
    }


    public class ResumenEstadoFacturaViewModel
    {
        public string Estado { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }


    public class ResumenRangoViewModel
    {
        public string Rango { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }


    public class DetalleFacturaViewModel
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public string NumeroOrden { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime FechaEmision { get; set; }
    }


    public class ReportesVentasViewModel
    {
        public decimal TotalVentas { get; set; }
        public decimal IngresosFacturados { get; set; }
        public decimal VentasDelMes { get; set; }
        public int TotalPedidos { get; set; }
        public int FacturasEmitidas { get; set; }
        public int PedidosPendientesPago { get; set; }

        public IReadOnlyList<ResumenEstadoVentasViewModel> PorEstado { get; set; } =
            Array.Empty<ResumenEstadoVentasViewModel>();

        public IReadOnlyList<ResumenMetodoPagoViewModel> PorMetodoPago { get; set; } =
            Array.Empty<ResumenMetodoPagoViewModel>();

        public IReadOnlyList<string> Meses { get; set; } =
            Array.Empty<string>();

        public IReadOnlyList<decimal> VentasPorMes { get; set; } =
            Array.Empty<decimal>();

        public IReadOnlyList<decimal> IngresosPorMes { get; set; } =
            Array.Empty<decimal>();

        public decimal TicketPromedio { get; set; }
        public decimal ImpuestosRecaudados { get; set; }
        public int PedidosFacturados { get; set; }
        public int PedidosSinFactura { get; set; }
        public int FacturasAnuladas { get; set; }

        public IReadOnlyList<ResumenEstadoFacturaViewModel>
            FacturasPorEstado { get; set; } =
                Array.Empty<ResumenEstadoFacturaViewModel>();

        public IReadOnlyList<ResumenRangoViewModel>
            PedidosPorRango { get; set; } =
                Array.Empty<ResumenRangoViewModel>();

        public IReadOnlyList<DetalleFacturaViewModel>
            UltimasFacturas { get; set; } =
                Array.Empty<DetalleFacturaViewModel>();
    }
}
