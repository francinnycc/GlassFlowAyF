using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Data;
using ClosedXML.Excel;
namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Administrador")]
public class FinanzasController(ApplicationDbContext db) : Controller
{
    public static readonly string[] Categorias = { "Materiales", "Mano de obra", "Transporte", "Herramientas", "Servicios", "Otros" };
    private string Usuario => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException();
    private async Task<FinanzasPanel> Panel(DateTime desde, DateTime hasta)
    {
        var fin = hasta.AddDays(1);
        return new FinanzasPanel { Desde = desde, Hasta = hasta, Pagos = await db.Compras.AsNoTracking().Where(x => x.FechaPago >= desde && x.FechaPago < fin).OrderByDescending(x => x.FechaPago).ToListAsync(), Gastos = await db.EgresosFinancieros.AsNoTracking().Where(x => x.Fecha >= desde && x.Fecha < fin).OrderByDescending(x => x.Fecha).ToListAsync(), Cierres = await db.CierresFinancieros.AsNoTracking().OrderByDescending(x => x.Registrado).ToListAsync(), Pendiente = await db.Compras.Where(x => x.FechaCompra >= desde && x.FechaCompra < fin && x.FechaPago == null && x.Estado == "Pendiente de pago").SumAsync(x => x.Total) };
    }
    private bool Rango(DateTime d, DateTime h) => d <= h && h <= DateTime.Today && (h - d).TotalDays <= 3660;
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        var d = desde?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); var h = hasta?.Date ?? DateTime.Today;
        if (!ModelState.IsValid || !Rango(d, h)) return BadRequest("Rango inválido"); return View(await Panel(d, h));
    }
    private IActionResult Aviso(string mensaje) { TempData["FinanzasMensaje"] = mensaje; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(6000000)]
    public async Task<IActionResult> Registrar(string concepto, string categoria, decimal monto, DateTime fecha, string? referencia, IFormFile? archivo)
    {
        fecha = fecha.Date;
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(concepto) || concepto.Length > 150 || !Categorias.Contains(categoria) || monto <= 0 || monto > 9999999999.99m || decimal.Round(monto, 2) != monto || fecha > DateTime.Today || fecha.Year < 2000 || referencia?.Length > 255) return Aviso("Datos de egreso inválidos.");
        byte[]? bytes = null;
        if (archivo != null) { if (archivo.Length > 5000000 || archivo.Length < 5) return Aviso("Comprobante inválido o superior a 5 MB."); using var ms = new MemoryStream(); await archivo.CopyToAsync(ms); bytes = ms.ToArray(); if (!bytes.Take(5).SequenceEqual(System.Text.Encoding.ASCII.GetBytes("%PDF-"))) return Aviso("Solo comprobantes PDF."); }
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await db.CierresFinancieros.AnyAsync(x => x.Desde <= fecha && x.Hasta >= fecha)) return Aviso("La fecha está cerrada.");
        db.EgresosFinancieros.Add(new EgresoFinanciero { Concepto = concepto.Trim(), Categoria = categoria, Monto = monto, Fecha = fecha, Referencia = referencia, Comprobante = bytes, UsuarioId = Usuario, Registrado = DateTime.Now }); await db.SaveChangesAsync(); await tx.CommitAsync(); return Aviso("Egreso registrado.");
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cerrar(string tipo, DateTime fecha)
    {
        var d = fecha.Date; if (!ModelState.IsValid || fecha.Year < 2000 || (tipo != "Diario" && tipo != "Semanal")) return Aviso("Cierre inválido.");
        if (tipo == "Semanal") d = d.AddDays(-((int)d.DayOfWeek + 6) % 7); var h = tipo == "Semanal" ? d.AddDays(6) : d;
        if (h >= DateTime.Today) return Aviso("Solo se pueden cerrar períodos terminados.");
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await db.CierresFinancieros.AnyAsync(x => x.Tipo == tipo && x.Desde == d)) return Aviso("El cierre ya existe.");
        var p = await Panel(d, h); db.CierresFinancieros.Add(new CierreFinanciero { Tipo = tipo, Desde = d, Hasta = h, Ingresos = p.Ingresos, Egresos = p.Egresos, UsuarioId = Usuario, Registrado = DateTime.Now }); await db.SaveChangesAsync(); await tx.CommitAsync(); return Aviso("Cierre registrado.");
    }
    public async Task<IActionResult> Comprobante(int id) { var b = await db.EgresosFinancieros.Where(x => x.Id == id).Select(x => x.Comprobante).FirstOrDefaultAsync(); return b == null ? NotFound() : File(b, "application/octet-stream", $"egreso-{id}.pdf"); }
    public async Task<IActionResult> Excel(DateTime desde, DateTime hasta)
    {
        desde = desde.Date; hasta = hasta.Date; if (!ModelState.IsValid || !Rango(desde, hasta)) return BadRequest(); var p = await Panel(desde, hasta); using var w = new XLWorkbook(); var s = w.AddWorksheet("Resumen"); s.Cell(1, 1).Value = "Ingresos CRC"; s.Cell(1, 2).Value = p.Ingresos; s.Cell(2, 1).Value = "Egresos CRC"; s.Cell(2, 2).Value = p.Egresos; s.Cell(3, 1).Value = "Flujo neto CRC"; s.Cell(3, 2).Value = p.Balance; s.Cell(4, 1).Value = "Desde"; s.Cell(4, 2).Value = desde; s.Cell(5, 1).Value = "Hasta"; s.Cell(5, 2).Value = hasta;
        var a = w.AddWorksheet("Ingresos"); a.Cell(1, 1).Value = "Orden"; a.Cell(1, 2).Value = "Pago"; a.Cell(1, 3).Value = "CRC"; int i = 2; foreach (var x in p.Pagos) { a.Cell(i, 1).Value = x.NumeroOrden; a.Cell(i, 2).Value = x.FechaPago!.Value; a.Cell(i++, 3).Value = x.Total; }
        var g = w.AddWorksheet("Egresos"); g.Cell(1, 1).Value = "Concepto"; g.Cell(1, 2).Value = "Fecha"; g.Cell(1, 3).Value = "CRC"; g.Cell(1, 4).Value = "Categoría"; i = 2; foreach (var x in p.Gastos) { g.Cell(i, 1).Value = x.Concepto; g.Cell(i, 2).Value = x.Fecha; g.Cell(i, 3).Value = x.Monto; g.Cell(i++, 4).Value = x.Categoria; }
        var c = w.AddWorksheet("Cierres"); c.Cell(1, 1).Value = "Tipo"; c.Cell(1, 2).Value = "Desde"; c.Cell(1, 3).Value = "Hasta"; c.Cell(1, 4).Value = "Ingresos"; c.Cell(1, 5).Value = "Egresos"; i = 2; foreach (var x in p.Cierres.Where(x => x.Desde <= hasta && x.Hasta >= desde)) { c.Cell(i, 1).Value = x.Tipo; c.Cell(i, 2).Value = x.Desde; c.Cell(i, 3).Value = x.Hasta; c.Cell(i, 4).Value = x.Ingresos; c.Cell(i++, 5).Value = x.Egresos; }
        foreach (var sh in w.Worksheets) { sh.Row(1).Style.Font.Bold = true; sh.Columns().AdjustToContents(); }
        using var ms = new MemoryStream(); w.SaveAs(ms); return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GlassFlow-Finanzas.xlsx");
    }
}
