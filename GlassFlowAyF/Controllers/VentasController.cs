using GlassFlowAyF.Data;
using GlassFlowAyF.Models.ViewModels;
using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Administrador")]
public class VentasController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(VentasFiltroViewModel filtro)
    {
        if (!ModelState.IsValid) return BadRequest("Filtros inválidos.");
        try { return View(await new VentasAnalyticsService(db).Consultar(filtro)); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
    }
    [HttpGet]
    public async Task<IActionResult> Excel(VentasFiltroViewModel filtro)
    {
        if (!ModelState.IsValid) return BadRequest("Filtros inválidos.");
        VentasDashboardViewModel m;
        try { m = await new VentasAnalyticsService(db).Consultar(filtro); } catch (ArgumentException e) { return BadRequest(e.Message); }
        using var wb = new XLWorkbook(); var s = wb.Worksheets.Add("Resumen");
        s.Cell(1, 1).Value = "GlassFlow Sales Analytics"; s.Cell(2, 1).Value = "Período"; s.Cell(2, 2).Value = $"{m.Desde:dd/MM/yyyy} - {m.Hasta:dd/MM/yyyy}";
        s.Cell(3, 1).Value = "Facturado CRC"; s.Cell(3, 2).Value = m.Facturado; s.Cell(4, 1).Value = "Cobrado CRC"; s.Cell(4, 2).Value = m.Cobrado; s.Cell(5, 1).Value = "Pendiente actual de órdenes del período CRC"; s.Cell(5, 2).Value = m.Pendiente; s.Cell(6, 1).Value = "Compras pagadas"; s.Cell(6, 2).Value = m.Ventas;
        s.Range("B3:B5").Style.NumberFormat.Format = "#,##0.00";
        var t = wb.Worksheets.Add("Transacciones"); string[] h = { "Orden", "Cliente", "Producto", "Cantidad", "Estado actual", "Fecha compra", "Fecha pago", "Factura", "Fecha emisión", "Total compra CRC", "Total factura CRC", "Factura emitida" };
        for (int i = 0; i < h.Length; i++) t.Cell(1, i + 1).Value = h[i]; int r = 2;
        foreach (var x in m.Filas) { t.Cell(r, 1).Value = x.Orden; t.Cell(r, 2).Value = x.Cliente; t.Cell(r, 3).Value = x.Producto; t.Cell(r, 4).Value = x.Cantidad; t.Cell(r, 5).Value = x.Estado; t.Cell(r, 6).Value = x.Compra; if (x.Pago.HasValue) t.Cell(r, 7).Value = x.Pago.Value; t.Cell(r, 8).Value = x.Factura; if (x.Emision.HasValue) t.Cell(r, 9).Value = x.Emision.Value; t.Cell(r, 10).Value = x.Total; t.Cell(r, 11).Value = x.TotalFactura; t.Cell(r, 12).Value = x.FacturaEmitida; r++; }
        var p = wb.Worksheets.Add("Productos"); p.Cell(1, 1).Value = "Producto"; p.Cell(1, 2).Value = "Unidades"; p.Cell(1, 3).Value = "Ingresos CRC"; r = 2; foreach (var x in m.Ranking) { p.Cell(r, 1).Value = x.Nombre; p.Cell(r, 2).Value = x.Cantidad; p.Cell(r, 3).Value = x.Ingreso; r++; }
        var g = wb.Worksheets.Add("Tendencia"); g.Cell(1, 1).Value = "Inicio intervalo"; g.Cell(1, 2).Value = "Facturado CRC"; g.Cell(1, 3).Value = "Cobrado CRC"; r = 2; foreach (var x in m.Serie) { g.Cell(r, 1).Value = x.Etiqueta; g.Cell(r, 2).Value = x.Facturado; g.Cell(r, 3).Value = x.Cobrado; r++; }
        foreach (var ws in wb.Worksheets) { var header = ws.Range(1, 1, 1, ws.LastColumnUsed()!.ColumnNumber()); header.Style.Fill.BackgroundColor = XLColor.FromHtml("#12334A"); header.Style.Font.FontColor = XLColor.White; header.Style.Font.Bold = true; ws.SheetView.FreezeRows(1); ws.Columns().AdjustToContents(); }
        using var ms = new MemoryStream(); wb.SaveAs(ms); return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"GlassFlow-Ventas-{m.Desde:yyyyMMdd}-{m.Hasta:yyyyMMdd}.xlsx");
    }
}
