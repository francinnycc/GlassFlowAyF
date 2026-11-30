using GlassFlowAyF.Data;
using GlassFlowAyF.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace GlassFlowAyF.Services;

public class VentasAnalyticsService(ApplicationDbContext db)
{
    public async Task<VentasDashboardViewModel> Consultar(VentasFiltroViewModel f)
    {
        var hoy = DateTime.Now.Date;
        var mes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicio = f.Periodo switch
        {
            "diario" => hoy,
            "semanal" => hoy.AddDays(-((int)hoy.DayOfWeek + 6) % 7),
            "quincenal" => hoy.Day <= 15 ? mes : mes.AddDays(15),
            "trimestral" => new DateTime(hoy.Year, ((hoy.Month - 1) / 3) * 3 + 1, 1),
            "semestral" => new DateTime(hoy.Year, hoy.Month <= 6 ? 1 : 7, 1),
            "anual" => new DateTime(hoy.Year, 1, 1),
            "personalizado" => f.Desde?.Date ?? mes,
            _ => mes
        };
        var fin = f.Periodo == "personalizado" ? f.Hasta?.Date ?? hoy : hoy;
        if (fin < inicio || (fin - inicio).TotalDays > 3660 || fin.Year >= 9999) throw new ArgumentException("Rango de fechas inválido (máximo 10 años).");
        var limite = fin.AddDays(1);
        bool Dentro(DateTime? d) => d.HasValue && d.Value >= inicio && d.Value < limite;
        var q = db.Compras.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.Cliente)) { var c = f.Cliente.Trim(); q = q.Where(x => x.Cotizacion!.SolicitudCotizacion!.NombreCliente.Contains(c) || x.Cotizacion.SolicitudCotizacion.Correo.Contains(c)); }
        if (f.ProductoId.HasValue) q = q.Where(x => x.Cotizacion!.SolicitudCotizacion!.ProductoId == f.ProductoId);
        if (!string.IsNullOrWhiteSpace(f.Estado)) q = q.Where(x => x.Estado == f.Estado);
        var filas = await q.Where(x => (x.FechaCompra >= inicio && x.FechaCompra < limite) || (x.FechaPago >= inicio && x.FechaPago < limite) || (x.Factura != null && x.Factura.FechaEmision >= inicio && x.Factura.FechaEmision < limite))
            .Select(x => new VentaFila(x.Id, x.NumeroOrden, x.Cotizacion!.SolicitudCotizacion!.NombreCliente, x.Cotizacion.SolicitudCotizacion.Producto != null ? x.Cotizacion.SolicitudCotizacion.Producto.Nombre : x.Cotizacion.SolicitudCotizacion.TipoProducto, x.Cotizacion.SolicitudCotizacion.Cantidad, x.Estado, x.FechaCompra, x.FechaPago, x.Factura != null ? x.Factura.NumeroFactura : "", x.Factura != null ? (DateTime?)x.Factura.FechaEmision : null, x.Total, x.Factura != null ? x.Factura.Total : 0m, x.Factura != null && x.Factura.Estado == "Emitida")).ToListAsync();
        var pagadas = filas.Where(x => Dentro(x.Pago)).ToList();
        var emitidas = filas.Where(x => x.FacturaEmitida && Dentro(x.Emision)).ToList();
        var m = new VentasDashboardViewModel { Filtro = f, Desde = inicio, Hasta = fin, Filas = filas.OrderByDescending(x => x.Compra).ToList(), Facturado = emitidas.Sum(x => x.TotalFactura), Cobrado = pagadas.Sum(x => x.Total), Ventas = pagadas.Count, Pendiente = filas.Where(x => Dentro(x.Compra) && x.Pago == null && x.Estado == "Pendiente de pago").Sum(x => x.Total), Productos = await db.Productos.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(), Estados = await db.Compras.Select(x => x.Estado).Distinct().OrderBy(x => x).ToListAsync() };
        m.Ranking = pagadas.GroupBy(x => x.Producto).Select(g => new VentaProducto(g.Key, g.Sum(x => x.Cantidad), g.Sum(x => x.Total))).OrderByDescending(x => x.Cantidad).ToList();
        int paso = Math.Max(1, (int)Math.Ceiling((fin - inicio).TotalDays / 11.0));
        for (var d = inicio; d <= fin; d = d.AddDays(paso)) { var e = d.AddDays(paso); m.Serie.Add(new VentaPunto(d.ToString("dd/MM/yy"), emitidas.Where(x => x.Emision >= d && x.Emision < e).Sum(x => x.TotalFactura), pagadas.Where(x => x.Pago >= d && x.Pago < e).Sum(x => x.Total))); }
        return m;
    }
}
