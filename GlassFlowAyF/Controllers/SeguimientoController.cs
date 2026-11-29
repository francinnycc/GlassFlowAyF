using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using GlassFlowAyF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Controllers
{
    /// <summary>
    /// Sprint 4B – Módulo 20: seguimiento y control de proyectos (HU-020).
    /// </summary>
    [Authorize]
    public class SeguimientoController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ISeguimientoProyectoService _servicio;
        private readonly UserManager<ApplicationUser> _userManager;

        public SeguimientoController(
            ApplicationDbContext db,
            ISeguimientoProyectoService servicio,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _servicio = servicio;
            _userManager = userManager;
        }

        // =====================================================
        // HU-020-01: ESTADO ACTUAL DE CADA PROYECTO
        // =====================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            var proyectos = await _db.SolicitudesCotizacion
                .AsNoTracking()
                .Include(s => s.Producto)
                .Include(s => s.Material)
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            ViewBag.Alertas = await _db.AlertasRetraso
                .AsNoTracking()
                .Where(a => a.EstadoAlerta == "Activa")
                .GroupBy(a => a.SolicitudCotizacionId)
                .Select(g => new { Id = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Total);

            return View(proyectos);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Detalle(int id)
        {
            var modelo = await _servicio.ObtenerProyectoAsync(id);

            if (modelo == null)
            {
                TempData["Error"] = "El proyecto solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(modelo);
        }

        // =====================================================
        // HU-020-02: ACTUALIZAR ESTADO
        // =====================================================

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstado(CambioEstadoProyectoViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = EstadosProyecto.MensajeEstadoObligatorio;
                return RedirectToAction(nameof(Detalle), new { id = modelo.SolicitudCotizacionId });
            }

            var resultado = await _servicio.CambiarEstadoAsync(
                modelo.SolicitudCotizacionId,
                modelo.Estado,
                User.Identity?.Name);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Exito ? "Estado actualizado correctamente." : resultado.Error;

            return RedirectToAction(nameof(Detalle), new { id = modelo.SolicitudCotizacionId });
        }

        // =====================================================
        // HU-020-04: HISTORIAL DE CAMBIOS
        // =====================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Historial(int id)
        {
            var solicitud = await _db.SolicitudesCotizacion
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null)
            {
                TempData["Error"] = "El proyecto solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Solicitud = solicitud;
            return View(await _servicio.ObtenerHistorialAsync(id));
        }

        // =====================================================
        // HU-020-03: CONSULTA DE PEDIDOS POR EL CLIENTE
        // =====================================================

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> MisPedidos()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return Unauthorized();

            return View(await _servicio.ObtenerPedidosClienteAsync(usuario.Id, usuario.Email));
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Pedido(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return Unauthorized();

            if (!await _servicio.PuedeVerPedidoAsync(id, usuario.Id, usuario.Email))
            {
                if (!await _db.Compras.AnyAsync(c => c.Id == id))
                {
                    TempData["Error"] = "El pedido solicitado no existe.";
                    return RedirectToAction(nameof(MisPedidos));
                }

                return Forbid();
            }

            var pedido = await _servicio.ObtenerPedidoAsync(id);
            if (pedido == null)
            {
                TempData["Error"] = "El pedido solicitado no existe.";
                return RedirectToAction(nameof(MisPedidos));
            }

            return View(pedido);
        }

        // =====================================================
        // HU-020-05: ALERTAS POR RETRASOS Y PLAZOS CONFIGURADOS
        // =====================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Alertas(bool soloActivas = true)
        {
            ViewBag.SoloActivas = soloActivas;
            ViewBag.HayPlazos = await _db.ConfigPlazosEstado.AnyAsync(p => p.Activo);
            return View(await _servicio.ObtenerAlertasAsync(soloActivas));
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EscanearAlertas()
        {
            var resultado = await _servicio.DetectarAlertasAsync();

            if (!resultado.HayConfig)
            {
                TempData["Error"] = "No existen tiempos máximos configurados por estado.";
            }
            else
            {
                TempData["Mensaje"] = resultado.Generadas == 0
                    ? "No se generaron alertas: todos los proyectos están dentro del plazo permitido."
                    : $"Se generaron {resultado.Generadas} alerta(s) por retraso.";
            }

            return RedirectToAction(nameof(Alertas));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Plazos()
        {
            return View(await _servicio.ObtenerPlazosAsync());
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult NuevoPlazo()
        {
            return View("EditarPlazo", new ConfigPlazoEstado
            {
                Estado = EstadosProyecto.Secuencia.First(),
                HorasMaximas = 48,
                Activo = true
            });
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EditarPlazo(int id)
        {
            var plazo = await _db.ConfigPlazosEstado.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (plazo == null)
            {
                TempData["Error"] = "La configuración de plazo no existe.";
                return RedirectToAction(nameof(Plazos));
            }

            return View(plazo);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarPlazo(ConfigPlazoEstado plazo)
        {
            if (!ModelState.IsValid) return View("EditarPlazo", plazo);

            var resultado = await _servicio.GuardarPlazoAsync(plazo, User.Identity?.Name);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Error;
                return View("EditarPlazo", plazo);
            }

            TempData["Mensaje"] = "Configuración de plazo guardada correctamente.";
            return RedirectToAction(nameof(Plazos));
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarPlazo(int id)
        {
            var resultado = await _servicio.AlternarPlazoAsync(id);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Exito ? "Estado de la configuración actualizado." : resultado.Error;

            return RedirectToAction(nameof(Plazos));
        }
    }
}
