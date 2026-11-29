using GlassFlowAyF.Data;
using GlassFlowAyF.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Services
{
    public class DashboardAdminService : IDashboardAdminService
    {
        private static readonly string[] Meses =
        {
            "Ene", "Feb", "Mar", "Abr", "May", "Jun",
            "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
        };

        private readonly ApplicationDbContext _context;

        public DashboardAdminService(
            ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<DashboardAdminViewModel> ObtenerAsync()
        {
            var hoy =
                DateTime.Today;

            var inicioMes =
                new DateTime(
                    hoy.Year,
                    hoy.Month,
                    1);

            var inicioAnterior =
                inicioMes.AddMonths(-1);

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
                            c.Estado,
                            c.Total,
                            c.FechaCompra
                        })
                    .ToListAsync();


            var facturas =
                await _context.Facturas
                    .AsNoTracking()
                    .Where(f =>
                        f.Estado ==
                        "Emitida")
                    .Select(f =>
                        new
                        {
                            f.Total,
                            f.FechaEmision,
                            MetodoPago =
                                f.Compra!.MetodoPago
                        })
                    .ToListAsync();


            var solicitudes =
                await _context.SolicitudesCotizacion
                    .AsNoTracking()
                    .Select(s =>
                        new
                        {
                            s.Estado
                        })
                    .ToListAsync();


            var visitasProgramadas =
                await _context.VisitasTecnicas
                    .CountAsync(v =>
                        v.Estado ==
                        "Programada");


            var instalacionesActivas =
                await _context.TrabajosInstalacion
                    .CountAsync(t =>
                        t.Estado !=
                        "Finalizada" &&
                        t.Estado !=
                        "Instalado");


            var solicitudesRecientes =
                await _context.SolicitudesCotizacion
                    .AsNoTracking()
                    .Include(s =>
                        s.Producto)
                    .OrderByDescending(s =>
                        s.FechaSolicitud)
                    .Take(5)
                    .ToListAsync();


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


            var solicitudesPorEstado =
                solicitudes
                    .GroupBy(s =>
                        s.Estado)
                    .Select(g =>
                        new DashboardConteoViewModel
                        {
                            Etiqueta =
                                g.Key,

                            Cantidad =
                                g.Count()
                        })
                    .OrderByDescending(x =>
                        x.Cantidad)
                    .ToList();


            var ingresosPorMetodoPago =
                facturas
                    .GroupBy(f =>
                        f.MetodoPago)
                    .Select(g =>
                        new ResumenMetodoPagoViewModel
                        {
                            MetodoPago =
                                g.Key,

                            Total =
                                g.Sum(f =>
                                    f.Total)
                        })
                    .OrderByDescending(x =>
                        x.Total)
                    .ToList();


            return new DashboardAdminViewModel
            {
                TotalVentas =
                    compras.Sum(c =>
                        c.Total),

                VentasDelMes =
                    compras
                        .Where(c =>
                            c.FechaCompra >=
                            inicioMes)
                        .Sum(c =>
                            c.Total),

                VentasMesAnterior =
                    compras
                        .Where(c =>
                            c.FechaCompra >=
                            inicioAnterior &&
                            c.FechaCompra <
                            inicioMes)
                        .Sum(c =>
                            c.Total),

                IngresosFacturados =
                    facturas.Sum(f =>
                        f.Total),

                TotalSolicitudes =
                    solicitudes.Count,

                SolicitudesPendientes =
                    solicitudes.Count(s =>
                        s.Estado ==
                        "Solicitado" ||
                        s.Estado ==
                        "En revisión"),

                PedidosPendientesPago =
                    compras.Count(c =>
                        c.Estado ==
                        "Pendiente de pago"),

                FacturasEmitidas =
                    facturas.Count,

                VisitasProgramadas =
                    visitasProgramadas,

                InstalacionesActivas =
                    instalacionesActivas,

                Meses =
                    inicios
                        .Select(i =>
                            Meses[i.Month - 1])
                        .ToList(),

                VentasPorMes =
                    ventasPorMes,

                IngresosPorMes =
                    ingresosPorMes,

                SolicitudesPorEstado =
                    solicitudesPorEstado,

                IngresosPorMetodoPago =
                    ingresosPorMetodoPago,

                SolicitudesRecientes =
                    solicitudesRecientes
            };
        }
    }
}
