using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Controllers
{
    // Sprint 4 – Módulo 19 (parte del administrador): evidencias y aprobación del cierre.
    // Requiere cambiar "public class InstalacionesController" por "public partial class InstalacionesController".
    public partial class InstalacionesController
    {
        // =====================================================
        // HU-019-04: CONSULTAR EVIDENCIAS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var trabajo = await _context.TrabajosInstalacion
                .AsNoTracking()
                .Include(t => t.Instalador)
                .Include(t => t.Etapas)
                .Include(t => t.Evidencias)
                .Include(t => t.SolicitudCotizacion)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trabajo == null)
            {
                TempData["Error"] = "La instalación no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            return View(trabajo);
        }

        // =====================================================
        // HU-019-05: APROBAR EL CIERRE
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprobarCierre(int id, bool confirmar)
        {
            var trabajo = await _context.TrabajosInstalacion
                .Include(t => t.Evidencias)
                .Include(t => t.SolicitudCotizacion)
                .Include(t => t.Compra)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trabajo == null)
            {
                TempData["Error"] = "La instalación no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            // Esc. 3: el administrador cancela -> no se cambia nada.
            if (!confirmar)
            {
                TempData["Mensaje"] = "Aprobación cancelada. La instalación se mantiene en su estado actual.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            if (trabajo.CierreAprobado)
            {
                TempData["Mensaje"] = "El cierre de esta instalación ya había sido aprobado.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            // Esc. 2: lista incompleta o sin evidencias.
            var faltantes = new List<string>();

            var pendientes = EstadosInstalacion.EtapasPendientes(trabajo);
            if (pendientes.Count > 0)
                faltantes.Add("la lista de verificación está incompleta (" + string.Join(", ", pendientes) + ")");

            if (!trabajo.Evidencias.Any())
                faltantes.Add("no hay fotografías de evidencia");

            if (faltantes.Count > 0)
            {
                TempData["Error"] = "No es posible aprobar el cierre hasta completar los requisitos: "
                                    + string.Join("; ", faltantes) + ".";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            // Esc. 1: cierre exitoso.
            var ahora = DateTime.Now;

            trabajo.CierreAprobado = true;
            trabajo.FechaCierreAprobado = ahora;
            trabajo.CierreAprobadoPor = User.Identity?.Name ?? "Administrador";
            trabajo.Estado = EstadosInstalacion.Instalado;
            trabajo.FechaFinalizacion ??= ahora;

            if (trabajo.SolicitudCotizacion != null &&
                trabajo.SolicitudCotizacion.Estado != "Finalizado")
                trabajo.SolicitudCotizacion.Estado = "Instalado";


            // Misma regla que existía antes: al terminar la instalación la compra queda finalizada.
            if (trabajo.Compra != null)
                trabajo.Compra.Estado = "Finalizada";

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cierre aprobado. El proyecto quedó en estado «Instalado».";
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}
