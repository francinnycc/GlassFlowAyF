using ClosedXML.Excel;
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
        // HU-022-04: RESUMEN GENERAL DE MATERIALES
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Resumen([FromQuery] FiltroViewModel filtro)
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

            var solicitudes = await consulta
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            var ids = solicitudes.Select(s => s.Id).ToList();
            var guardados = await _db.AnalisisMateriales
                .AsNoTracking()
                .Where(a => ids.Contains(a.SolicitudCotizacionId))
                .ToDictionaryAsync(a => a.SolicitudCotizacionId);

            var proyectos = new List<ResumenProyectoViewModel>();

            foreach (var solicitud in solicitudes)
            {
                var actual = CalculadoraMateriales.Calcular(solicitud);
                guardados.TryGetValue(solicitud.Id, out var guardado);

                if (actual.Exito)
                {
                    var datos = actual.Analisis!;

                    proyectos.Add(new ResumenProyectoViewModel
                    {
                        SolicitudId = solicitud.Id,
                        Cliente = solicitud.NombreCliente,
                        Producto = solicitud.Producto?.Nombre ?? solicitud.TipoProducto,
                        Estado = solicitud.Estado,
                        FechaSolicitud = solicitud.FechaSolicitud,
                        Calculado = guardado != null,
                        Desactualizado = EsDesactualizado(guardado, datos),
                        Materiales = ConstruirMateriales(datos, solicitud),
                        AreaNetaM2 = datos.AreaNetaM2,
                        LaminasNecesarias = datos.LaminasNecesarias,
                        BarrasPerfil = datos.BarrasPerfil,
                        PorcentajeDesperdicio = datos.PorcentajeDesperdicio,
                        PesoEstimadoKg = datos.PesoEstimadoKg
                    });
                }
                else if (guardado != null && DatosSuficientes(guardado))
                {
                    proyectos.Add(new ResumenProyectoViewModel
                    {
                        SolicitudId = solicitud.Id,
                        Cliente = solicitud.NombreCliente,
                        Producto = solicitud.Producto?.Nombre ?? solicitud.TipoProducto,
                        Estado = solicitud.Estado,
                        FechaSolicitud = solicitud.FechaSolicitud,
                        Calculado = true,
                        Desactualizado = true,
                        Motivo = string.Join(" ", actual.Errores),
                        Materiales = ConstruirMateriales(guardado, solicitud),
                        AreaNetaM2 = guardado.AreaNetaM2,
                        LaminasNecesarias = guardado.LaminasNecesarias,
                        BarrasPerfil = guardado.BarrasPerfil,
                        PorcentajeDesperdicio = guardado.PorcentajeDesperdicio,
                        PesoEstimadoKg = guardado.PesoEstimadoKg
                    });
                }
                else
                {
                    proyectos.Add(new ResumenProyectoViewModel
                    {
                        SolicitudId = solicitud.Id,
                        Cliente = solicitud.NombreCliente,
                        Producto = solicitud.Producto?.Nombre ?? solicitud.TipoProducto,
                        Estado = solicitud.Estado,
                        FechaSolicitud = solicitud.FechaSolicitud,
                        SinDatos = true,
                        Motivo = string.Join(" ", actual.Errores)
                    });
                }
            }

            filtro.Estados = await _db.SolicitudesCotizacion
                .Select(s => s.Estado)
                .Distinct()
                .OrderBy(e => e)
                .ToListAsync();
            filtro.Placeholder = "Cliente, producto o número de proyecto";
            ViewBag.Filtro = filtro;

            return View(new ResumenConsumoViewModel
            {
                Proyectos = proyectos,
                TieneProyectos = solicitudes.Count > 0
            });
        }

        // =====================================================
        // HU-022-05: REPORTE Y EXPORTACIÓN A EXCEL
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Reporte(int id)
        {
            var modelo = await ConstruirReporteAsync(id);

            if (modelo == null)
                return RedirectToAction(nameof(Detalle), new { id });

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarReporte(int id)
        {
            var modelo = await ConstruirReporteAsync(id);

            if (modelo == null)
                return RedirectToAction(nameof(Detalle), new { id });

            var solicitud = modelo.Solicitud;
            var analisis = modelo.Analisis;

            using var workbook = new XLWorkbook();
            var hoja = workbook.Worksheets.Add("Optimización");

            hoja.Cell("A1").Value = "GLASSFLOW A&F";
            hoja.Cell("A2").Value = "REPORTE DE OPTIMIZACIÓN DE MATERIALES";
            hoja.Range("A1:B1").Merge();
            hoja.Range("A2:B2").Merge();
            hoja.Cell("A1").Style.Font.Bold = true;
            hoja.Cell("A1").Style.Font.FontSize = 20;
            hoja.Cell("A2").Style.Font.Bold = true;
            hoja.Cell("A2").Style.Font.FontSize = 14;

            var fila = 4;
            hoja.Cell(fila, 1).Value = "Proyecto";
            hoja.Cell(fila, 2).Value = $"#{solicitud.Id}";
            fila++;
            hoja.Cell(fila, 1).Value = "Cliente";
            hoja.Cell(fila, 2).Value = solicitud.NombreCliente;
            fila++;
            hoja.Cell(fila, 1).Value = "Producto";
            hoja.Cell(fila, 2).Value = solicitud.Producto?.Nombre ?? solicitud.TipoProducto;
            fila++;
            hoja.Cell(fila, 1).Value = "Estado";
            hoja.Cell(fila, 2).Value = solicitud.Estado;
            fila++;
            hoja.Cell(fila, 1).Value = "Fecha de cálculo";
            hoja.Cell(fila, 2).Value = analisis.FechaCalculo;
            hoja.Cell(fila, 2).Style.DateFormat.Format = "dd/MM/yyyy hh:mm";
            fila += 2;

            hoja.Cell(fila, 1).Value = "MATERIALES Y CANTIDADES ESTIMADAS";
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            fila++;
            hoja.Cell(fila, 1).Value = "Material";
            hoja.Cell(fila, 2).Value = "Cantidad";
            hoja.Cell(fila, 3).Value = "Valor";
            hoja.Cell(fila, 4).Value = "Unidad";
            hoja.Range(fila, 1, fila, 4).Style.Font.Bold = true;
            fila++;

            foreach (var material in modelo.Materiales)
            {
                hoja.Cell(fila, 1).Value = material.Material;
                hoja.Cell(fila, 2).Value = material.Cantidad;
                hoja.Cell(fila, 3).Value = material.Valor;
                hoja.Cell(fila, 4).Value = material.Unidad;
                fila++;
            }

            fila++;
            hoja.Cell(fila, 1).Value = "MÉTRICAS DE DESPERDICIO";
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            fila++;

            var metricas = new (string Nombre, string Valor)[]
            {
                ("Área neta (m²)", analisis.AreaNetaM2.ToString("0.###")),
                ("Área consumida (m²)", analisis.AreaConsumidaM2.ToString("0.###")),
                ("Láminas necesarias", analisis.LaminasNecesarias.ToString()),
                ("Desperdicio de vidrio (m²)", analisis.DesperdicioM2.ToString("0.###")),
                ("Desperdicio de vidrio (%)", analisis.PorcentajeDesperdicio.ToString("0.##") + " %"),
                ("Retazo reutilizable (m²)", analisis.RetazoReutilizableM2.ToString("0.###")),
                ("Perímetro total (m)", analisis.PerimetroTotalM.ToString("0.##")),
                ("Barras de perfil", analisis.BarrasPerfil.ToString()),
                ("Sobrante de perfil (m)", analisis.SobrantePerfilM.ToString("0.##")),
                ("Desperdicio de perfil (%)", analisis.PorcentajeDesperdicioPerfil.ToString("0.##") + " %"),
                ("Peso estimado (kg)", analisis.PesoEstimadoKg?.ToString("0.##") ?? "No disponible")
            };

            foreach (var metrica in metricas)
            {
                hoja.Cell(fila, 1).Value = metrica.Nombre;
                hoja.Cell(fila, 2).Value = metrica.Valor;
                fila++;
            }

            fila++;
            hoja.Cell(fila, 1).Value = "RECOMENDACIONES";
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            fila++;

            foreach (var recomendacion in modelo.Recomendaciones)
            {
                hoja.Cell(fila, 1).Value = "•";
                hoja.Cell(fila, 2).Value = recomendacion;
                fila++;
            }

            if (!string.IsNullOrWhiteSpace(analisis.Advertencias))
            {
                fila++;
                hoja.Cell(fila, 1).Value = "ADVERTENCIAS";
                hoja.Cell(fila, 1).Style.Font.Bold = true;
                fila++;
                hoja.Cell(fila, 2).Value = analisis.Advertencias;
            }

            hoja.Column(1).Width = 32;
            hoja.Column(2).Width = 85;
            hoja.Column(3).Width = 14;
            hoja.Column(4).Width = 16;
            hoja.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Optimizacion_{solicitud.Id}.xlsx");
        }

        // =====================================================
        // AUXILIAR
        // =====================================================

        private static bool DatosSuficientes(AnalisisMaterial analisis) =>
            analisis.AreaNetaM2 > 0m && analisis.LaminasNecesarias > 0 && analisis.Cantidad > 0;

        private static bool EsDesactualizado(AnalisisMaterial? guardado, AnalisisMaterial actual) =>
            guardado == null ||
            guardado.AnchoPiezaM != actual.AnchoPiezaM ||
            guardado.AltoPiezaM != actual.AltoPiezaM ||
            guardado.Cantidad != actual.Cantidad ||
            guardado.GrosorMm != actual.GrosorMm ||
            guardado.LaminasNecesarias != actual.LaminasNecesarias;

        private static IReadOnlyList<MaterialEstimadoViewModel> ConstruirMateriales(
            AnalisisMaterial analisis,
            SolicitudCotizacion solicitud)
        {
            var materiales = new List<MaterialEstimadoViewModel>
            {
                new()
                {
                    Material = $"Vidrio - {solicitud.Material?.Nombre ?? "sin tipo registrado"}",
                    Cantidad = $"{analisis.LaminasNecesarias} lámina(s) de {analisis.LaminaLargoM:0.##} x {analisis.LaminaAnchoM:0.##} m",
                    Valor = analisis.AreaNetaM2,
                    Unidad = "m² netos"
                },
                new()
                {
                    Material = "Perfil de aluminio",
                    Cantidad = $"{analisis.BarrasPerfil} barra(s) de {ParametrosOptimizacion.BarraPerfilM:0.#} m",
                    Valor = analisis.PerimetroTotalM,
                    Unidad = "m lineales"
                }
            };

            if (analisis.PesoEstimadoKg.HasValue)
            {
                materiales.Add(new MaterialEstimadoViewModel
                {
                    Material = "Peso estimado del vidrio",
                    Cantidad = "Según espesor registrado",
                    Valor = analisis.PesoEstimadoKg.Value,
                    Unidad = "kg"
                });
            }

            return materiales;
        }

        private async Task<ReporteOptimizacionViewModel?> ConstruirReporteAsync(int id)
        {
            var solicitud = await CargarSolicitudAsync(id, asNoTracking: true);

            if (solicitud == null)
            {
                TempData["Error"] = "La solicitud no fue encontrada.";
                return null;
            }

            var analisis = await _db.AnalisisMateriales
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.SolicitudCotizacionId == id);

            if (analisis == null || !DatosSuficientes(analisis))
            {
                TempData["Error"] = "No existen datos suficientes para generar el reporte. "
                                    + "Complete los datos del proyecto y calcule los materiales primero.";
                return null;
            }

            var recomendaciones = string.IsNullOrWhiteSpace(analisis.Recomendaciones)
                ? CalculadoraMateriales.GenerarRecomendaciones(analisis)
                : analisis.Recomendaciones
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

            return new ReporteOptimizacionViewModel
            {
                Solicitud = solicitud,
                Analisis = analisis,
                Materiales = ConstruirMateriales(analisis, solicitud),
                Recomendaciones = recomendaciones
            };
        }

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
