using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ClosedXML.Excel;
namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Administrador")]
public class SmartCutController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.OrdenesProduccion.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
    public async Task<IActionResult> Detalle(int id) { return await Cargar(id, new SmartCutViewModel()); }
    private async Task<IActionResult> Cargar(int id, SmartCutViewModel m)
    {
        var orden = await db.OrdenesProduccion.FindAsync(id); if (orden == null) return NotFound();
        ViewBag.Orden = orden; ViewBag.Materiales = await db.Materiales.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).ToListAsync();
        ViewBag.Historial = await db.OptimizacionesMaterial.AsNoTracking().Include(x => x.Material).Where(x => x.OrdenProduccionId == id).OrderByDescending(x => x.Id).ToListAsync(); return View("Detalle", m);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Calcular(int id, SmartCutViewModel m)
    {
        if (!await db.OrdenesProduccion.AnyAsync(x => x.Id == id)) return NotFound();
        if (!await db.Materiales.AnyAsync(x => x.Id == m.MaterialId && x.Activo)) ModelState.AddModelError("MaterialId", "Seleccioná un material activo.");
        if (!ModelState.IsValid) return await Cargar(id, m);
        var r = new OptimizacionMaterial { OrdenProduccionId = id, MaterialId = m.MaterialId, AnchoLamina = m.AnchoLamina, AltoLamina = m.AltoLamina, AnchoPieza = m.AnchoPieza, AltoPieza = m.AltoPieza, Cantidad = m.Cantidad, Separacion = m.Separacion, PermitirGiro = m.PermitirGiro, CostoLamina = m.CostoLamina, UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "" };
        if (!SmartCutService.Calcular(r)) { ModelState.AddModelError("", "La pieza no cabe en la lámina."); return await Cargar(id, m); }
        db.OptimizacionesMaterial.Add(r); await db.SaveChangesAsync(); TempData["SmartCut"] = "Estimación guardada."; return RedirectToAction(nameof(Detalle), new { id });
    }
    public async Task<IActionResult> Reporte(int id)
    {
        var r = await db.OptimizacionesMaterial.AsNoTracking().Include(x => x.Material).Include(x => x.OrdenProduccion).FirstOrDefaultAsync(x => x.Id == id); if (r == null) return NotFound();
        using var wb = new XLWorkbook(); var ws = wb.Worksheets.Add("SmartCut");
        string[] labels = { "Orden", "Material", "Fecha UTC", "Lámina ancho mm", "Lámina alto mm", "Pieza ancho mm", "Pieza alto mm", "Cantidad", "Separación mm", "Giro aplicado", "Láminas", "Capacidad por lámina", "Área útil m²", "Área total m²", "Área restante m²", "Área restante %", "Costo por lámina CRC", "Costo estimado CRC", "Nota" };
        string[] values = { r.OrdenProduccion.NumeroOrden, r.Material.Nombre, r.FechaUtc.ToString("u"), r.AnchoLamina.ToString(), r.AltoLamina.ToString(), r.AnchoPieza.ToString(), r.AltoPieza.ToString(), r.Cantidad.ToString(), r.Separacion.ToString(), r.Girado ? "Sí" : "No", r.Laminas.ToString(), r.Capacidad.ToString(), r.AreaUtil.ToString("F4"), r.AreaTotal.ToString("F4"), r.Sobrante.ToString("F4"), r.Desperdicio.ToString("F2"), r.CostoLamina.ToString("F2"), r.CostoTotal.ToString("F2"), "Estimación conceptual; no es consumo real ni plano de corte." };
        for (int i = 0; i < labels.Length; i++) { ws.Cell(i + 1, 1).Value = labels[i]; ws.Cell(i + 1, 2).Value = values[i]; }
        ws.Column(1).Style.Font.Bold = true; ws.Columns().AdjustToContents(); using var ms = new MemoryStream(); wb.SaveAs(ms); return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SmartCut-{id}.xlsx");
    }
}
