using GlassFlowAyF.Data;
using GlassFlowAyF.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Services
{
    public class ReportesVentasService : IReportesVentasService
    {
        private static readonly string[] Meses =
        {
            "Ene", "Feb", "Mar", "Abr", "May", "Jun",
            "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
        };

        private readonly ApplicationDbContext _context;

        public ReportesVentasService(
            ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ReportesVentasViewModel> ObtenerResumenAsync()
        {
            var inicioMes =
                new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1);

            var inicios =
                Enumerable
                    .Range(0, 6)
                    .Select(i =>
                        inicioMes.AddMonths(i - 5))
                    .ToList();

            var compras =
                await _context.Compras
                    .AsNoTracking()
                    .Select(c =>
                        new
                        {
                            c.Id,
                            c.Estado,
                            c.Total,
                            c.FechaCompra
                        })
                    .ToListAsync();


            var todasLasFacturas =
                await _context.Facturas
                    .AsNoTracking()
                    .Select(f =>
                        new
                        {
                            f.Id,
                            f.CompraId,
                            f.NumeroFactura,
                            f.Estado,
                            f.Total,
                            f.Impuesto,
                            f.FechaEmision,
                            NumeroOrden =
                                f.Compra!.NumeroOrden,
                            MetodoPago =
                                f.Compra!.MetodoPago
                        })
                    .ToListAsync();


            var facturas =
                todasLasFacturas
                    .Where(f =>
                        f.Estado ==
                        "Emitida")
                    .ToList();


            var totalVentas =
                compras.Sum(c =>
                    c.Total);

            var totalFacturado =
                facturas.Sum(f =>
                    f.Total);

            var porEstado =
                compras
                    .GroupBy(c =>
                        c.Estado)
                    .Select(g =>
                        new ResumenEstadoVentasViewModel
                        {
                            Estado =
                                g.Key,

                            Cantidad =
                                g.Count(),

                            Total =
                                g.Sum(c =>
                                    c.Total)
                        })
                    .OrderByDescending(x =>
                        x.Total)
                    .ToList();


            var porMetodoPago =
                facturas
                    .GroupBy(f =>
                        f.MetodoPago)
                    .Select(g =>
                        new ResumenMetodoPagoViewModel
                        {
                            MetodoPago =
                                g.Key,

                            Cantidad =
                                g.Count(),

                            Total =
                                g.Sum(f =>
                                    f.Total)
                        })
                    .OrderByDescending(x =>
                        x.Total)
                    .ToList();


            foreach (var metodo in porMetodoPago)
            {
                metodo.Participacion =
                    totalFacturado > 0
                        ? metodo.Total /
                          totalFacturado *
                          100
                        : 0;
            }


            var facturasPorEstado =
                todasLasFacturas
                    .GroupBy(f =>
                        f.Estado)
                    .Select(g =>
                        new ResumenEstadoFacturaViewModel
                        {
                            Estado =
                                g.Key,

                            Cantidad =
                                g.Count(),

                            Total =
                                g.Sum(f =>
                                    f.Total)
                        })
                    .OrderByDescending(x =>
                        x.Total)
                    .ToList();


            var rangos =
                new (string Rango, Func<decimal, bool> Incluye)[]
                {
                    (
                        "Menos de ₡50 mil",
                        total =>
                            total < 50000m
                    ),
                    (
                        "₡50 - ₡100 mil",
                        total =>
                            total >= 50000m &&
                            total < 100000m
                    ),
                    (
                        "₡100 mil o más",
                        total =>
                            total >= 100000m
                    )
                };

            var pedidosPorRango =
                rangos
                    .Select(rango =>
                        new ResumenRangoViewModel
                        {
                            Rango =
                                rango.Rango,

                            Cantidad =
                                compras.Count(c =>
                                    rango.Incluye(
                                        c.Total)),

                            Total =
                                compras
                                    .Where(c =>
                                        rango.Incluye(
                                            c.Total))
                                    .Sum(c =>
                                        c.Total)
                        })
                    .ToList();


            var pedidosFacturados =
                facturas
                    .Select(f =>
                        f.CompraId)
                    .Distinct()
                    .Count();

            var pedidosSinFactura =
                Math.Max(
                    0,
                    compras
                        .Select(c =>
                            c.Id)
                        .Distinct()
                        .Count() -
                    pedidosFacturados);


            var ultimasFacturas =
                todasLasFacturas
                    .OrderByDescending(f =>
                        f.FechaEmision)
                    .Take(5)
                    .Select(f =>
                        new DetalleFacturaViewModel
                        {
                            Id =
                                f.Id,

                            NumeroFactura =
                                f.NumeroFactura,

                            NumeroOrden =
                                f.NumeroOrden,

                            Estado =
                                f.Estado,

                            MetodoPago =
                                f.MetodoPago,

                            Total =
                                f.Total,

                            FechaEmision =
                                f.FechaEmision
                        })
                    .ToList();


            var ventasPorMes =
                inicios
                    .Select(inicio =>
                        compras
                            .Where(c =>
                                c.FechaCompra >=
                                inicio &&
                                c.FechaCompra <
                                inicio.AddMonths(1))
                            .Sum(c =>
                                c.Total))
                    .ToList();


            var ingresosPorMes =
                inicios
                    .Select(inicio =>
                        facturas
                            .Where(f =>
                                f.FechaEmision >=
                                inicio &&
                                f.FechaEmision <
                                inicio.AddMonths(1))
                            .Sum(f =>
                                f.Total))
                    .ToList();


            return new ReportesVentasViewModel
            {
                TotalVentas =
                    totalVentas,

                IngresosFacturados =
                    totalFacturado,

                VentasDelMes =
                    compras
                        .Where(c =>
                            c.FechaCompra >=
                            inicioMes)
                        .Sum(c =>
                            c.Total),

                TotalPedidos =
                    compras.Count,

                FacturasEmitidas =
                    facturas.Count,

                PedidosPendientesPago =
                    compras.Count(c =>
                        c.Estado ==
                        "Pendiente de pago"),

                TicketPromedio =
                    compras.Count > 0
                        ? totalVentas /
                          compras.Count
                        : 0,

                ImpuestosRecaudados =
                    facturas.Sum(f =>
                        f.Impuesto),

                PedidosFacturados =
                    pedidosFacturados,

                PedidosSinFactura =
                    pedidosSinFactura,

                FacturasAnuladas =
                    todasLasFacturas.Count(f =>
                        f.Estado ==
                        "Anulada"),

                PorEstado =
                    porEstado,

                PorMetodoPago =
                    porMetodoPago,

                FacturasPorEstado =
                    facturasPorEstado,

                PedidosPorRango =
                    pedidosPorRango,

                UltimasFacturas =
                    ultimasFacturas,

                Meses =
                    inicios
                        .Select(i =>
                            Meses[i.Month - 1])
                        .ToList(),

                VentasPorMes =
                    ventasPorMes,

                IngresosPorMes =
                    ingresosPorMes
            };
        }
    }
}
