using ClosedXML.Excel;
using GlassFlowAyF.Data;
using GlassFlowAyF.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Administrador")]
public class TecnicosAnalyticsController : Controller
{
    private readonly ApplicationDbContext _db;
    public TecnicosAnalyticsController(ApplicationDbContext db) => _db = db;
    private async Task<TecnicosAnalyticsViewModel> Consultar(DateTime? desde, DateTime? hasta, string? tecnicoId, string? estado)
    {
        var hoy = DateTime.Today;
        var a = (desde ?? new DateTime(hoy.Year, hoy.Month, 1)).Date;
        var b = (hasta ?? hoy).Date;
        if (a > b || b == DateTime.MaxValue.Date) throw new ArgumentException("Rango de fechas inválido.");
        var fin = b.AddDays(1);
        var baseQuery = _db.TrabajosInstalacion.AsNoTracking();
        var ids = await baseQuery.Where(t => t.InstaladorId != null).Select(t => t.InstaladorId).Distinct().ToListAsync();
        var tecnicos = await _db.Users.AsNoTracking().Where(u => ids.Contains(u.Id)).OrderBy(u => u.NombreCompleto).ToListAsync();
        var estados = await baseQuery.Select(t => t.Estado).Distinct().OrderBy(x => x).ToListAsync();
        var q = baseQuery.Where(t => t.FechaInstalacion >= a && t.FechaInstalacion < fin);
        if (!string.IsNullOrWhiteSpace(tecnicoId)) q = q.Where(t => t.InstaladorId == tecnicoId);
        if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(t => t.Estado == estado);
        var trabajos = await q.Include(t => t.Instalador).Include(t => t.Evidencias).OrderByDescending(t => t.FechaInstalacion).ToListAsync();
        return new() { Desde = a, Hasta = b, TecnicoId = tecnicoId, Estado = estado, Tecnicos = tecnicos, Estados = estados, Trabajos = trabajos };
    }
    [HttpGet]
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? tecnicoId, string? estado)
    {
        if (!ModelState.IsValid) return BadRequest("Filtros inválidos.");
        try { return View(await Consultar(desde, hasta, tecnicoId, estado)); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }
    [HttpGet]
    public async Task<IActionResult> Excel(DateTime? desde, DateTime? hasta, string? tecnicoId, string? estado)
    {
        if (!ModelState.IsValid) return BadRequest("Filtros inválidos.");
        TecnicosAnalyticsViewModel m;
        try { m = await Consultar(desde, hasta, tecnicoId, estado); } catch (ArgumentException ex) { return BadRequest(ex.Message); }
        using var wb = new XLWorkbook();
        var s = wb.Worksheets.Add("Resumen");
        s.Cell(1, 1).Value = "Indicador"; s.Cell(1, 2).Value = "Valor";
        s.Cell(2, 1).Value = "Desde (fecha programada)"; s.Cell(2, 2).Value = m.Desde;
        s.Cell(3, 1).Value = "Hasta"; s.Cell(3, 2).Value = m.Hasta; s.Range("B2:B3").Style.DateFormat.Format = "dd/MM/yyyy";
        s.Cell(4, 1).Value = "Instalaciones"; s.Cell(4, 2).Value = m.Trabajos.Count;
        s.Cell(5, 1).Value = "Finalizadas"; s.Cell(5, 2).Value = m.Finalizadas;
        s.Cell(6, 1).Value = "Pendientes"; s.Cell(6, 2).Value = m.Pendientes;
        s.Cell(7, 1).Value = "Canceladas"; s.Cell(7, 2).Value = m.Canceladas;
        s.Cell(8, 1).Value = "Tasa de finalización"; s.Cell(8, 2).Value = m.Tasa / 100m; s.Cell(8, 2).Style.NumberFormat.Format = "0.00%";
        s.Cell(9, 1).Value = "Horas promedio de revisión"; if (m.PromedioRevision is double h) s.Cell(9, 2).Value = h; else s.Cell(9, 2).Value = "Sin datos";
        s.Cell(10, 1).Value = "Técnico"; s.Cell(10, 2).Value = m.Tecnicos.FirstOrDefault(t => t.Id == m.TecnicoId)?.NombreCompleto ?? "Todos";
        s.Cell(11, 1).Value = "Estado"; s.Cell(11, 2).Value = m.Estado ?? "Todos";
        var r = wb.Worksheets.Add("Por técnico"); Cabecera(r, "Técnico", "Asignadas", "Finalizadas", "Pendientes", "Canceladas", "Checklist promedio %", "Evidencias");
        int i = 2;
        foreach (var g in m.Trabajos.GroupBy(t => t.InstaladorId)) { var n = g.Count(); var f = g.Count(t => t.Estado == "Finalizada"); var c = g.Count(t => t.Estado == "Cancelada"); r.Cell(i, 1).Value = g.First().Instalador?.NombreCompleto ?? "Sin asignar"; r.Cell(i, 2).Value = n; r.Cell(i, 3).Value = f; r.Cell(i, 4).Value = n - f - c; r.Cell(i, 5).Value = c; r.Cell(i, 6).Value = g.Average(t => TecnicosAnalyticsViewModel.Pasos(t)) / 6d; r.Cell(i, 6).Style.NumberFormat.Format = "0.00%"; r.Cell(i++, 7).Value = g.Sum(t => t.Evidencias.Count); }
        var d = wb.Worksheets.Add("Instalaciones"); Cabecera(d, "ID", "Técnico", "Cliente", "Producto", "Fecha programada", "Estado", "Pasos completos", "Evidencias", "Horas revisión", "Cierre aprobado UTC"); i = 2;
        foreach (var t in m.Trabajos) { d.Cell(i, 1).Value = t.Id; d.Cell(i, 2).Value = t.Instalador?.NombreCompleto ?? "Sin asignar"; d.Cell(i, 3).Value = t.Cliente; d.Cell(i, 4).Value = t.Producto; d.Cell(i, 5).Value = t.FechaInstalacion; d.Cell(i, 5).Style.DateFormat.Format = "dd/MM/yyyy HH:mm"; d.Cell(i, 6).Value = t.Estado; d.Cell(i, 7).Value = TecnicosAnalyticsViewModel.Pasos(t); d.Cell(i, 8).Value = t.Evidencias.Count; if (TecnicosAnalyticsViewModel.HorasRevision(t) is double horas) d.Cell(i, 9).Value = horas; if (t.FechaAprobacionCierre is DateTime fecha) { d.Cell(i, 10).Value = fecha; d.Cell(i, 10).Style.DateFormat.Format = "dd/MM/yyyy HH:mm"; } i++; }
        foreach (var hoja in wb.Worksheets) { var encabezado = hoja.Range(1, 1, 1, hoja.LastColumnUsed()!.ColumnNumber()); encabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#15364A"); encabezado.Style.Font.FontColor = XLColor.White; encabezado.Style.Font.Bold = true; hoja.SheetView.FreezeRows(1); hoja.ColumnsUsed().AdjustToContents(); }
        using var stream = new MemoryStream(); wb.SaveAs(stream); return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GlassFlow-Tecnicos.xlsx");
    }
    private static void Cabecera(IXLWorksheet hoja, params string[] titulos) { for (int j = 0; j < titulos.Length; j++) hoja.Cell(1, j + 1).Value = titulos[j]; }
}
