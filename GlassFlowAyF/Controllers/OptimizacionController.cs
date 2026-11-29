using GlassFlowAyF.Data;
using GlassFlowAyF.Extensions;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using GlassFlowAyF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Controllers
{
    /// <summary>
    /// Sprint 4 – Módulo 22 (HU-022-01, 02 y 03): cálculo de materiales,
    /// porcentaje de desperdicio y recomendaciones de optimización.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class OptimizacionController : Controller
    {
        private readonly ApplicationDbContext _db;

        public OptimizacionController(ApplicationDbContext db)
        {
            _db = db;
        }

        // =====================================================
        // LISTADO DE PROYECTOS (SOLICITUDES)
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] FiltroViewModel filtro)
        {
            var consulta = _db.SolicitudesCotizacion
                .AsNoTracking()
                .Include(s => s.Producto)
                .Include(s => s.Material)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Buscar))
            {
                var texto = filtro.Buscar.Trim();
                var esNumero = int.TryParse(texto.TrimStart('#'), out var numero);

                consulta = consulta.Where(s =>
                    s.NombreCliente.Contains(texto) ||
                    s.TipoProducto.Contains(texto) ||
                    (s.Producto != null && s.Producto.Nombre.Contains(texto)) ||
                    (esNumero && s.Id == numero));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Estado))
                consulta = consulta.Where(s => s.Estado == filtro.Estado);

            if (filtro.Desde.HasValue)
                consulta = consulta.Where(s => s.FechaSolicitud >= filtro.Desde.Value.Date);

            if (filtro.Hasta.HasValue)
                consulta = consulta.Where(s => s.FechaSolicitud < filtro.Hasta.Value.Date.AddDays(1));

            var pagina = await consulta
                .OrderByDescending(s => s.FechaSolicitud)
                .PaginarAsync(filtro.Pagina, filtro.TamanoPagina);

            var ids = pagina.Registros.Select(s => s.Id).ToList();

            ViewBag.Analisis = await _db.AnalisisMateriales
                .AsNoTracking()
                .Where(a => ids.Contains(a.SolicitudCotizacionId))
                .ToDictionaryAsync(a => a.SolicitudCotizacionId);

            filtro.Estados = await _db.SolicitudesCotizacion
                .Select(s => s.Estado)
                .Distinct()
                .OrderBy(e => e)
                .ToListAsync();
            filtro.Placeholder = "Cliente, producto o número de solicitud";

            ViewBag.Filtro = filtro;
            ViewBag.Paginacion = pagina.Paginacion;

            return View(pagina);
        }

        // =====================================================
        // DETALLE DEL ANÁLISIS (HU-022-02 y HU-022-03, esc. consulta)
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var solicitud = await CargarSolicitudAsync(id, asNoTracking: true);

            if (solicitud == null)
            {
                TempData["Error"] = "La solicitud no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            var analisis = await _db.AnalisisMateriales
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.SolicitudCotizacionId == id);

            var actual = CalculadoraMateriales.Calcular(solicitud);

            var modelo = new OptimizacionDetalleViewModel
            {
                Solicitud = solicitud,
                Analisis = analisis,
                Faltantes = actual.Errores
            };

            // HU-022-02 esc. 3: ¿cambiaron las medidas después del último cálculo?
            if (analisis != null && actual.Analisis != null)
            {
                modelo.Desactualizado =
                    analisis.AnchoPiezaM != actual.Analisis.AnchoPiezaM ||
                    analisis.AltoPiezaM != actual.Analisis.AltoPiezaM ||
                    analisis.Cantidad != actual.Analisis.Cantidad ||
                    analisis.GrosorMm != actual.Analisis.GrosorMm;
            }

            if (!string.IsNullOrWhiteSpace(analisis?.Recomendaciones))
            {
                modelo.Recomendaciones = analisis!.Recomendaciones!
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();
            }

            return View(modelo);
        }

        // =====================================================
        // HU-022-01: CALCULAR MATERIALES
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calcular(int id)
        {
            var solicitud = await CargarSolicitudAsync(id, asNoTracking: true);

            if (solicitud == null)
            {
                TempData["Error"] = "La solicitud no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = CalculadoraMateriales.Calcular(solicitud);

            // Esc. 2: información insuficiente.
            if (!resultado.Exito)
            {
                TempData["Error"] = "Es necesario completar la información del proyecto antes de continuar. "
                                    + string.Join(" ", resultado.Errores);
                return RedirectToAction(nameof(Detalle), new { id });
            }

            var usuario = User.Identity?.Name ?? "Administrador";
            var nuevo = resultado.Analisis!;

            var existente = await _db.AnalisisMateriales
                .FirstOrDefaultAsync(a => a.SolicitudCotizacionId == id);

            if (existente == null)
            {
                nuevo.CalculadoPor = CalculadoraMateriales.Truncar(usuario, 120);
                _db.AnalisisMateriales.Add(nuevo);
            }
            else
            {
                // HU-022-02 esc. 3: un nuevo cálculo actualiza el análisis existente.
                var teniaRecomendaciones = !string.IsNullOrWhiteSpace(existente.Recomendaciones);

                CalculadoraMateriales.CopiarResultado(nuevo, existente);
                existente.CalculadoPor = CalculadoraMateriales.Truncar(usuario, 120);

                if (teniaRecomendaciones)
                {
                    existente.Recomendaciones = CalculadoraMateriales.Truncar(
                        string.Join("\n", CalculadoraMateriales.GenerarRecomendaciones(existente)), 3000);
                    existente.FechaRecomendaciones = DateTime.Now;
                }
            }

            await _db.SaveChangesAsync();

            TempData["Mensaje"] = existente == null
                ? "Cálculo de materiales generado correctamente."
                : "Cálculo de materiales actualizado con la información más reciente del proyecto.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        // =====================================================
        // HU-022-03: GENERAR RECOMENDACIONES
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarRecomendaciones(int id)
        {
            var analisis = await _db.AnalisisMateriales
                .FirstOrDefaultAsync(a => a.SolicitudCotizacionId == id);

            // Esc. 2: sin datos suficientes.
            if (analisis == null)
            {
                TempData["Error"] = "No es posible generar recomendaciones hasta completar los datos del proyecto y calcular los materiales.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            var lineas = CalculadoraMateriales.GenerarRecomendaciones(analisis);

            analisis.Recomendaciones = CalculadoraMateriales.Truncar(string.Join("\n", lineas), 3000);
            analisis.FechaRecomendaciones = DateTime.Now;

            await _db.SaveChangesAsync();

            TempData["Mensaje"] = "Recomendaciones de optimización generadas.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        // =====================================================
        // AUXILIAR
        // =====================================================

        private Task<SolicitudCotizacion?> CargarSolicitudAsync(int id, bool asNoTracking)
        {
            IQueryable<SolicitudCotizacion> consulta = _db.SolicitudesCotizacion
                .Include(s => s.Producto)
                .Include(s => s.Material);

            if (asNoTracking)
                consulta = consulta.AsNoTracking();

            return consulta.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
