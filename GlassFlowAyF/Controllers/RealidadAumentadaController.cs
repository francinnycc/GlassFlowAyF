using System.Security.Claims;
using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Controllers;

[Authorize(Roles = "Cliente,Administrador,Cotizador,Disenador")]
public class RealidadAumentadaController(ApplicationDbContext db, IWebHostEnvironment environment) : Controller
{
    private string UsuarioId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    private bool EsPersonal => User.IsInRole("Administrador") || User.IsInRole("Cotizador") || User.IsInRole("Disenador");
    private async Task<IQueryable<SolicitudCotizacion>> Permitidas()
    {
        var query = db.SolicitudesCotizacion.AsNoTracking();
        if (EsPersonal) return query;
        var email = await db.Users.Where(x => x.Id == UsuarioId).Select(x => x.Email).SingleOrDefaultAsync();
        return query.Where(x => email != null && x.Correo == email);
    }
    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1)
    {
        pagina = Math.Max(1, pagina);
        ViewBag.Pagina = pagina;
        return View(await (await Permitidas()).OrderByDescending(x => x.Id).Skip((pagina - 1) * 25).Take(25).ToListAsync());
    }
    [Authorize(Roles = "Administrador,Cotizador,Disenador"), HttpGet]
    public async Task<IActionResult> Configurar()
    {
        var directory = Path.Combine(environment.WebRootPath, "models");
        ViewBag.Modelos = Directory.Exists(directory) ? Directory.GetFiles(directory, "*.glb")
            .Select(x => "/models/" + Path.GetFileName(x)).Where(x => ModeloDisponible(x) != null).ToArray() : Array.Empty<string>();
        return View(await db.Productos.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync());
    }
    [Authorize(Roles = "Administrador,Cotizador,Disenador"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Configurar(int productoId, string? modelo)
    {
        if (!string.IsNullOrEmpty(modelo) && ModeloDisponible(modelo) == null) return BadRequest("Modelo no disponible.");
        var producto = await db.Productos.FindAsync(productoId);
        if (producto == null) return NotFound();
        producto.Modelo3DUrl = string.IsNullOrEmpty(modelo) ? null : modelo;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Configurar));
    }
    [HttpGet]
    public async Task<IActionResult> Visualizar(int id)
    {
        var solicitud = await (await Permitidas()).Include(x => x.Producto).SingleOrDefaultAsync(x => x.Id == id);
        if (solicitud == null) return NotFound();
        var propuesta = await db.PropuestasVisuales.AsNoTracking().Where(x => x.SolicitudCotizacionId == id)
            .OrderByDescending(x => x.VersionMayor).ThenByDescending(x => x.VersionMenor).ThenByDescending(x => x.Id).FirstOrDefaultAsync();
        ViewBag.Modelo = ModeloDisponible(propuesta?.Modelo3DUrl ?? solicitud.Producto?.Modelo3DUrl);
        ViewBag.Error = propuesta == null ? "El proyecto no cuenta con una propuesta visual. Genere primero el diseño correspondiente."
            : ViewBag.Modelo == null ? "El producto no cuenta con un modelo 3D disponible." : null;
        ViewBag.Propuesta = propuesta?.Titulo;
        return View(solicitud);
    }
    private string? ModeloDisponible(string? url)
    {
        // Solo modelos locales, sin rutas arbitrarias ni recursos externos.
        if (url == null || !System.Text.RegularExpressions.Regex.IsMatch(url, @"^/models/[a-zA-Z0-9_-]+\.glb$")) return null;
        return System.IO.File.Exists(Path.Combine(environment.WebRootPath, url.TrimStart('/'))) ? url : null;
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Iniciar(int solicitudId)
    {
        var solicitud = await (await Permitidas()).Include(x => x.Producto).SingleOrDefaultAsync(x => x.Id == solicitudId);
        if (solicitud == null) return NotFound();
        var propuesta = await db.PropuestasVisuales.Where(x => x.SolicitudCotizacionId == solicitudId)
            .OrderByDescending(x => x.VersionMayor).ThenByDescending(x => x.VersionMenor).ThenByDescending(x => x.Id).FirstOrDefaultAsync();
        if (propuesta == null || ModeloDisponible(propuesta.Modelo3DUrl ?? solicitud.Producto?.Modelo3DUrl) == null)
            return BadRequest("No hay propuesta o modelo 3D disponible.");
        var sesion = new SesionRA { UsuarioId = UsuarioId, SolicitudCotizacionId = solicitudId, PropuestaVisualId = propuesta.Id };
        db.SesionesRA.Add(sesion);
        await db.SaveChangesAsync();
        return Json(new { id = sesion.Id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(Guid id, string estado, string? variante)
    {
        if (estado is not ("Activa" or "Completada" or "Interrumpida") || variante?.Length > 120) return BadRequest();
        var now = DateTime.UtcNow;
        // Transición atómica: un heartbeat o beacon tardío nunca reabre una sesión terminada.
        await db.SesionesRA.Where(x => x.Id == id && x.UsuarioId == UsuarioId && x.Estado == "Activa")
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Estado, estado)
                .SetProperty(x => x.UltimaActividadUtc, now)
                .SetProperty(x => x.FinUtc, estado == "Activa" ? (DateTime?)null : now)
                .SetProperty(x => x.Variante, variante));
        return NoContent();
    }
    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> Historial(int pagina = 1)
    {
        var limite = DateTime.UtcNow.AddMinutes(-2);
        await db.SesionesRA.Where(x => x.Estado == "Activa" && x.UltimaActividadUtc < limite)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Estado, "Interrumpida").SetProperty(x => x.FinUtc, x => x.UltimaActividadUtc));
        pagina = Math.Max(1, pagina);
        ViewBag.Pagina = pagina;
        return View(await db.SesionesRA.AsNoTracking().OrderByDescending(x => x.InicioUtc).Skip((pagina - 1) * 50).Take(50).ToListAsync());
    }
}
