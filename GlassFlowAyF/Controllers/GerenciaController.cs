using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.Data;
using System.Security.Claims;
namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Administrador")]
public class GerenciaController(ApplicationDbContext db) : Controller
{
    private static readonly string[] Unidades = { "unidad", "lámina", "m", "m²", "kg", "litro" };
    private bool Rango(DateTime d, DateTime h) => ModelState.IsValid && d.Year >= 2000 && d <= h && h.Year <= 2100 && (h - d).TotalDays <= 3660;
    private async Task<GerenciaPanel> Panel(DateTime d, DateTime h)
    {
        var f = h.AddDays(1); var p = new GerenciaPanel { Desde = d, Hasta = h };
        var pagos = db.Compras.AsNoTracking().Where(x => x.FechaPago >= d && x.FechaPago < f);
        p.Ingresos = await pagos.SumAsync(x => x.Total); p.Pagadas = await pagos.CountAsync();
        p.Facturado = await db.Set<Factura>().Where(x => x.Estado == "Emitida" && x.FechaEmision >= d && x.FechaEmision < f).SumAsync(x => x.Total);
        p.Egresos = await db.EgresosFinancieros.Where(x => x.Fecha >= d && x.Fecha < f).SumAsync(x => x.Monto);
        p.Pendiente = await db.Compras.Where(x => x.FechaCompra >= d && x.FechaCompra < f && x.FechaPago == null && x.Estado == "Pendiente de pago").SumAsync(x => x.Total);
        p.Trabajos = await db.Set<TrabajoInstalacion>().AsNoTracking().Where(x => x.FechaInstalacion >= d && x.FechaInstalacion < f).ToListAsync(); p.Instalaciones = p.Trabajos.Count; p.Finalizadas = p.Trabajos.Count(x => x.Estado == "Finalizada");
        p.Produccion = await db.OrdenesProduccion.AsNoTracking().Where(x => x.FechaCreacion >= d && x.FechaCreacion < f).ToListAsync();
        p.Requerimientos = await db.OrdenesProduccionMateriales.AsNoTracking().Include(x => x.Material).Include(x => x.OrdenProduccion).Where(x => x.OrdenProduccion.FechaCreacion >= d && x.OrdenProduccion.FechaCreacion < f).ToListAsync();
        p.Estimaciones = await db.OptimizacionesMaterial.AsNoTracking().Include(x => x.Material).Include(x => x.OrdenProduccion).Where(x => x.OrdenProduccion.FechaCreacion >= d && x.OrdenProduccion.FechaCreacion < f).ToListAsync();
        p.Materiales = await db.Materiales.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync();
        var movimientos = await db.MovimientosInventario.AsNoTracking().Include(x => x.Material).OrderByDescending(x => x.Id).ToListAsync();
        p.Movimientos = movimientos.Where(x => x.Fecha >= d && x.Fecha < f).ToList();
        p.Existencias = movimientos.GroupBy(x => new { x.MaterialId, x.Material.Nombre, x.Unidad }).Select(g => new ExistenciaGerencial(g.Key.MaterialId, g.Key.Nombre, g.Key.Unidad, g.Where(x => x.Tipo == "Entrada").Sum(x => x.Cantidad), g.Where(x => x.Tipo == "Salida").Sum(x => x.Cantidad))).OrderBy(x => x.Material).ToList();
        return p;
    }
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta) { var d = desde?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); var h = hasta?.Date ?? DateTime.Today; if (!Rango(d, h)) return BadRequest("Rango inválido"); return View(await Panel(d, h)); }
    private IActionResult Aviso(string m) { TempData["GerenciaMensaje"] = m; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(int materialId, string unidad, string tipo, decimal cantidad, string referencia)
    {
        if (!ModelState.IsValid || !Unidades.Contains(unidad) || (tipo != "Entrada" && tipo != "Salida") || cantidad <= 0 || cantidad > 9999999999.99m || decimal.Round(cantidad, 2) != cantidad || string.IsNullOrWhiteSpace(referencia) || referencia.Length > 200) return Aviso("Datos de movimiento inválidos.");
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (!await db.Materiales.AnyAsync(x => x.Id == materialId)) return Aviso("Material inexistente.");
        var q = db.MovimientosInventario.Where(x => x.MaterialId == materialId && x.Unidad == unidad);
        var saldo = await q.SumAsync(x => x.Tipo == "Entrada" ? x.Cantidad : -x.Cantidad);
        if (tipo == "Salida" && cantidad > saldo) return Aviso("Existencias insuficientes.");
        db.MovimientosInventario.Add(new MovimientoInventario { MaterialId = materialId, Unidad = unidad, Tipo = tipo, Cantidad = cantidad, Referencia = referencia.Trim(), UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException(), Fecha = DateTime.Now });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return Aviso("Movimiento registrado.");
    }
    public async Task<IActionResult> Excel(DateTime desde, DateTime hasta)
    {
        var d = desde.Date; var h = hasta.Date; if (!Rango(d, h)) return BadRequest(); var p = await Panel(d, h); using var w = new XLWorkbook();
        IXLWorksheet Hoja(string nombre, params string[] titulos) { var s = w.AddWorksheet(nombre); for (int j = 0; j < titulos.Length; j++) s.Cell(1, j + 1).Value = titulos[j]; return s; }
        var r = Hoja("Resumen", "Indicador", "Valor"); r.Cell(2, 1).Value = "Desde"; r.Cell(2, 2).Value = d; r.Cell(3, 1).Value = "Hasta"; r.Cell(3, 2).Value = h; int i = 4; foreach (var x in new (string, decimal)[] { ("Facturado CRC", p.Facturado), ("Ingresos CRC", p.Ingresos), ("Egresos CRC", p.Egresos), ("Flujo neto CRC", p.Ingresos - p.Egresos), ("Pendiente CRC", p.Pendiente), ("Compras pagadas", p.Pagadas), ("Instalaciones", p.Instalaciones), ("Finalizadas", p.Finalizadas) }) { r.Cell(i, 1).Value = x.Item1; r.Cell(i++, 2).Value = x.Item2; }
        var a = Hoja("Producción", "Orden", "Estado", "Creación"); i = 2; foreach (var x in p.Produccion) { a.Cell(i, 1).Value = x.NumeroOrden; a.Cell(i, 2).Value = x.Estado; a.Cell(i++, 3).Value = x.FechaCreacion; }
        var b = Hoja("Instalaciones", "ID", "Cliente", "Producto", "Fecha programada", "Estado"); i = 2; foreach (var x in p.Trabajos) { b.Cell(i, 1).Value = x.Id; b.Cell(i, 2).Value = x.Cliente; b.Cell(i, 3).Value = x.Producto; b.Cell(i, 4).Value = x.FechaInstalacion; b.Cell(i++, 5).Value = x.Estado; }
        var c = Hoja("Existencias actuales", "Material", "Unidad", "Entradas", "Salidas", "Saldo"); i = 2; foreach (var x in p.Existencias) { c.Cell(i, 1).Value = x.Material; c.Cell(i, 2).Value = x.Unidad; c.Cell(i, 3).Value = x.Entradas; c.Cell(i, 4).Value = x.Salidas; c.Cell(i++, 5).Value = x.Saldo; }
        var m = Hoja("Movimientos", "Fecha", "Material", "Unidad", "Tipo", "Cantidad", "Referencia", "Responsable"); i = 2; foreach (var x in p.Movimientos) { m.Cell(i, 1).Value = x.Fecha; m.Cell(i, 2).Value = x.Material.Nombre; m.Cell(i, 3).Value = x.Unidad; m.Cell(i, 4).Value = x.Tipo; m.Cell(i, 5).Value = x.Cantidad; m.Cell(i, 6).Value = x.Referencia; m.Cell(i++, 7).Value = x.UsuarioId; }
        var q = Hoja("Requerimientos", "Orden", "Material", "Cantidad", "Unidad", "Disponibilidad confirmada"); i = 2; foreach (var x in p.Requerimientos) { q.Cell(i, 1).Value = x.OrdenProduccion.NumeroOrden; q.Cell(i, 2).Value = x.Material.Nombre; q.Cell(i, 3).Value = x.Cantidad; q.Cell(i, 4).Value = x.Unidad; q.Cell(i++, 5).Value = x.ConfirmadoDisponible; }
        var e = Hoja("SmartCut estimaciones", "Orden", "Material", "Láminas", "Costo estimado CRC", "Sobrante %"); i = 2; foreach (var x in p.Estimaciones) { e.Cell(i, 1).Value = x.OrdenProduccion.NumeroOrden; e.Cell(i, 2).Value = x.Material.Nombre; e.Cell(i, 3).Value = x.Laminas; e.Cell(i, 4).Value = x.CostoTotal; e.Cell(i++, 5).Value = x.Desperdicio; }
        foreach (var s in w.Worksheets) { var row = s.Range(1, 1, 1, s.LastColumnUsed()!.ColumnNumber()); row.Style.Fill.BackgroundColor = XLColor.FromHtml("#173A50"); row.Style.Font.FontColor = XLColor.White; row.Style.Font.Bold = true; s.SheetView.FreezeRows(1); s.Columns().AdjustToContents(); }
        using var ms = new MemoryStream(); w.SaveAs(ms); return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GlassFlow-Gerencia.xlsx");
    }
}
