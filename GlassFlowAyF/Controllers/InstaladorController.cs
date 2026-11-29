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
    [Authorize(Roles = "Instalador")]
    public class InstaladorController : Controller
    {
        private const int MaxFotosPorCarga = 10;

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public InstaladorController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // =====================================================
        // PANEL
        // =====================================================

        public async Task<IActionResult> MiPanel()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Unauthorized();

            var trabajos = await _context.TrabajosInstalacion
                .AsNoTracking()
                .Where(t => t.InstaladorId == usuario.Id)
                .OrderBy(t => t.FechaInstalacion)
                .ToListAsync();

            ViewBag.Pendientes = trabajos.Count(t => t.Estado == EstadosInstalacion.Programada);
            ViewBag.EnProceso = trabajos.Count(t => t.Estado == EstadosInstalacion.TrabajoEnProceso);
            ViewBag.Finalizados = trabajos.Count(t =>
                t.Estado == EstadosInstalacion.Finalizada ||
                t.Estado == EstadosInstalacion.Instalado);

            return View(trabajos);
        }

        // =====================================================
        // DETALLE (sin cambios respecto a la versión anterior)
        // =====================================================

        public async Task<IActionResult> Details(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            var trabajo = await _context.TrabajosInstalacion
                .Include(t => t.SolicitudCotizacion).ThenInclude(s => s!.Producto)
                .Include(t => t.SolicitudCotizacion).ThenInclude(s => s!.Material)
                .Include(t => t.SolicitudCotizacion).ThenInclude(s => s!.Fotografias)
                .FirstOrDefaultAsync(t => t.Id == id && t.InstaladorId == usuario!.Id);

            if (trabajo == null)
                return NotFound();

            return View(trabajo);
        }

        // =====================================================
        // HU-019-01 / HU-019-02: LISTA DE VERIFICACIÓN
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Checklist(int id)
        {
            var (trabajo, error) = await ObtenerTrabajoAsync(id);
            if (error != null) return error;

            return View(ConstruirModelo(trabajo!));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checklist(ChecklistInstalacionViewModel form, string? accion)
        {
            var (trabajo, error) = await ObtenerTrabajoAsync(form.Id);
            if (error != null) return error;

            if (trabajo!.CierreAprobado)
            {
                TempData["Error"] = "Esta instalación ya fue cerrada y aprobada; no admite más cambios.";
                return RedirectToAction(nameof(Checklist), new { id = trabajo.Id });
            }

            var errores = new List<string>();
            var nuevos = new Dictionary<string, string>();
            var recibidos = form.Etapas ?? new List<EtapaChecklistItem>();

            // ---- Validación de cada etapa (HU-019-02 esc. 2 y 3) ----
            foreach (var (clave, titulo) in EstadosInstalacion.Etapas)
            {
                var item = recibidos.FirstOrDefault(e => e.Clave == clave);
                var estado = item?.Estado?.Trim();

                if (string.IsNullOrEmpty(estado))
                    errores.Add($"Seleccione un estado para la etapa «{titulo}».");
                else if (!EstadosInstalacion.EstadosEtapa.Contains(estado))
                    errores.Add($"El estado seleccionado para la etapa «{titulo}» no es válido.");
                else
                    nuevos[clave] = estado;
            }

            if ((form.Observaciones?.Length ?? 0) > 1000)
                errores.Add("Las observaciones no pueden superar 1000 caracteres.");

            // ---- Validación para finalizar (HU-019-01 esc. 3 y HU-019-03 esc. 3) ----
            if (errores.Count == 0 && accion == "finalizar")
            {
                var pendientes = EstadosInstalacion.Etapas
                    .Where(e => nuevos[e.Clave] != EstadosInstalacion.Completada)
                    .Select(e => e.Titulo)
                    .ToList();

                if (pendientes.Count > 0)
                    errores.Add("Complete todos los puntos de la lista antes de finalizarla. Pendientes: "
                                + string.Join(", ", pendientes) + ".");

                if (!trabajo.Evidencias.Any())
                    errores.Add("Adjunte al menos una fotografía como evidencia antes de finalizar la instalación.");
            }

            if (errores.Count > 0)
            {
                var modelo = ConstruirModelo(trabajo);
                modelo.Observaciones = form.Observaciones;

                foreach (var item in modelo.Etapas)
                {
                    if (item.Clave != null && nuevos.TryGetValue(item.Clave, out var enviado))
                        item.Estado = enviado;
                }

                ViewBag.Errores = errores;
                return View(modelo);
            }

            // ---- Guardar ----
            var ahora = DateTime.Now;

            foreach (var (clave, estado) in nuevos)
            {
                var etapa = trabajo.Etapas.FirstOrDefault(e => e.Clave == clave);

                if (etapa == null)
                {
                    trabajo.Etapas.Add(new InstalacionEtapa
                    {
                        TrabajoInstalacionId = trabajo.Id,
                        Clave = clave,
                        Estado = estado,
                        FechaActualizacion = ahora
                    });
                }
                else if (etapa.Estado != estado)
                {
                    etapa.Estado = estado;
                    etapa.FechaActualizacion = ahora;
                }

                // Se mantienen las banderas históricas para no romper otras pantallas.
                EstadosInstalacion.AsignarBandera(trabajo, clave, estado == EstadosInstalacion.Completada);
            }

            trabajo.Observaciones = form.Observaciones?.Trim();

            var hayAvance = nuevos.Values.Any(v => v != EstadosInstalacion.Pendiente);

            if (accion == "finalizar")
            {
                trabajo.Estado = EstadosInstalacion.Finalizada;
                trabajo.FechaFinalizacion = ahora;

                _context.Notificaciones.Add(new Notificacion
                {
                    DestinatarioRol = EstadosRevision.RolAdministrador,
                    Tipo = "Tarea",
                    Titulo = "Instalación lista para aprobar el cierre",
                    Mensaje = $"El instalador finalizó la lista de la instalación #INS-{trabajo.Id:D5} " +
                              $"({trabajo.Cliente}). Revise las evidencias y apruebe el cierre.",
                    Url = $"/Instalaciones/Detalle/{trabajo.Id}",
                    SolicitudCotizacionId = trabajo.SolicitudCotizacionId,
                    Fecha = ahora
                });

                TempData["Mensaje"] = "Lista finalizada. Queda pendiente la aprobación del cierre por el administrador.";
            }
            else
            {
                // Si ya estaba finalizada y se desmarcó algo, vuelve a "En proceso".
                if (trabajo.Estado == EstadosInstalacion.Finalizada && !EstadosInstalacion.ListaCompleta(trabajo))
                {
                    trabajo.Estado = EstadosInstalacion.TrabajoEnProceso;
                    trabajo.FechaFinalizacion = null;
                }

                if (trabajo.Estado == EstadosInstalacion.Programada && hayAvance)
                    trabajo.Estado = EstadosInstalacion.TrabajoEnProceso;

                TempData["Mensaje"] = "Avance actualizado correctamente.";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Checklist), new { id = trabajo.Id });
        }

        // =====================================================
        // HU-019-03: EVIDENCIAS (FOTOGRAFÍAS FINALES)
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirEvidencias(int id, List<IFormFile> fotos)
        {
            var (trabajo, error) = await ObtenerTrabajoAsync(id);
            if (error != null) return error;

            if (trabajo!.CierreAprobado)
            {
                TempData["Error"] = "Esta instalación ya fue cerrada y aprobada; no admite más evidencias.";
                return RedirectToAction(nameof(Checklist), new { id });
            }

            var archivos = (fotos ?? new List<IFormFile>()).Where(f => f != null && f.Length > 0).ToList();

            if (archivos.Count == 0)
            {
                TempData["Error"] = "Seleccione al menos una fotografía para cargar.";
                return RedirectToAction(nameof(Checklist), new { id });
            }

            if (archivos.Count > MaxFotosPorCarga)
            {
                TempData["Error"] = $"Puede cargar un máximo de {MaxFotosPorCarga} fotografías por vez.";
                return RedirectToAction(nameof(Checklist), new { id });
            }

            // Todo o nada: si una foto es inválida no se guarda ninguna.
            var problemas = new List<string>();
            foreach (var archivo in archivos)
            {
                var problema = await ValidadorImagen.ValidarAsync(archivo);
                if (problema != null) problemas.Add(problema);
            }

            if (problemas.Count > 0)
            {
                TempData["Error"] = string.Join(" ", problemas);
                return RedirectToAction(nameof(Checklist), new { id });
            }

            var carpeta = Path.Combine(_environment.WebRootPath, "uploads", "instalaciones", id.ToString());
            Directory.CreateDirectory(carpeta);

            var usuario = User.Identity?.Name ?? "Instalador";

            foreach (var archivo in archivos)
            {
                var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
                var nombreArchivo = $"{Guid.NewGuid()}{extension}";

                await using (var stream = new FileStream(Path.Combine(carpeta, nombreArchivo), FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                _context.InstalacionEvidencias.Add(new InstalacionEvidencia
                {
                    TrabajoInstalacionId = id,
                    RutaArchivo = $"/uploads/instalaciones/{id}/{nombreArchivo}",
                    NombreOriginal = CalculadoraMateriales.Truncar(Path.GetFileName(archivo.FileName), 255),
                    TipoContenido = CalculadoraMateriales.Truncar(archivo.ContentType ?? string.Empty, 100),
                    CargadaPor = CalculadoraMateriales.Truncar(usuario, 120),
                    FechaCarga = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = archivos.Count == 1
                ? "Se registró 1 fotografía de evidencia."
                : $"Se registraron {archivos.Count} fotografías de evidencia.";

            return RedirectToAction(nameof(Checklist), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarEvidencia(int id, int evidenciaId)
        {
            var (trabajo, error) = await ObtenerTrabajoAsync(id);
            if (error != null) return error;

            if (trabajo!.CierreAprobado)
            {
                TempData["Error"] = "Esta instalación ya fue cerrada y aprobada; no se pueden quitar evidencias.";
                return RedirectToAction(nameof(Checklist), new { id });
            }

            var evidencia = trabajo.Evidencias.FirstOrDefault(e => e.Id == evidenciaId);

            if (evidencia == null)
            {
                TempData["Error"] = "La fotografía indicada no existe.";
                return RedirectToAction(nameof(Checklist), new { id });
            }

            var rutaFisica = Path.Combine(
                _environment.WebRootPath,
                evidencia.RutaArchivo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            _context.InstalacionEvidencias.Remove(evidencia);
            await _context.SaveChangesAsync();

            if (System.IO.File.Exists(rutaFisica))
                System.IO.File.Delete(rutaFisica);

            TempData["Mensaje"] = "Fotografía eliminada.";
            return RedirectToAction(nameof(Checklist), new { id });
        }

        // =====================================================
        // AUXILIARES
        // =====================================================

        /// <summary>
        /// Busca el trabajo y verifica que sea del instalador actual (HU-019-01 esc. 2).
        /// </summary>
        private async Task<(TrabajoInstalacion? Trabajo, IActionResult? Error)> ObtenerTrabajoAsync(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return (null, Unauthorized());

            var trabajo = await _context.TrabajosInstalacion
                .Include(t => t.Etapas)
                .Include(t => t.Evidencias)
                .Include(t => t.SolicitudCotizacion)
                .Include(t => t.Compra)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trabajo == null)
                return (null, NotFound());

            if (trabajo.InstaladorId != usuario.Id)
            {
                TempData["Error"] = "No tiene permisos para acceder a la lista de verificación de este trabajo.";
                return (null, RedirectToAction(nameof(MiPanel)));
            }

            return (trabajo, null);
        }

        private static ChecklistInstalacionViewModel ConstruirModelo(TrabajoInstalacion trabajo)
        {
            var modelo = new ChecklistInstalacionViewModel
            {
                Id = trabajo.Id,
                Cliente = trabajo.Cliente,
                Producto = trabajo.Producto,
                Estado = trabajo.Estado,
                CierreAprobado = trabajo.CierreAprobado,
                Observaciones = trabajo.Observaciones,
                Evidencias = trabajo.Evidencias.OrderBy(e => e.FechaCarga).ToList()
            };

            foreach (var (clave, titulo) in EstadosInstalacion.Etapas)
            {
                var etapa = trabajo.Etapas.FirstOrDefault(e => e.Clave == clave);

                // Si aún no hay registro de la etapa, se parte de las banderas históricas.
                var estado = etapa?.Estado
                    ?? (EstadosInstalacion.Bandera(trabajo, clave)
                        ? EstadosInstalacion.Completada
                        : EstadosInstalacion.Pendiente);

                modelo.Etapas.Add(new EtapaChecklistItem
                {
                    Clave = clave,
                    Titulo = titulo,
                    Estado = estado
                });
            }

            return modelo;
        }
    }
}
