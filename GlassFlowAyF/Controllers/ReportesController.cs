using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlassFlowAyF.Controllers
{
    // =========================================================
    // CONTROL DE VENTAS E INGRESOS - SOLO ADMINISTRADOR
    // =========================================================

    [Authorize(Roles = "Administrador")]
    public class ReportesController : Controller
    {
        private const string TipoExcel =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private const string TipoPdf =
            "application/pdf";

        private readonly IReportesVentasService _reportesVentas;
        private readonly IReportesExportService _reportesExport;

        public ReportesController(
            IReportesVentasService reportesVentas,
            IReportesExportService reportesExport)
        {
            _reportesVentas = reportesVentas;
            _reportesExport = reportesExport;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var modelo =
                await _reportesVentas
                    .ObtenerResumenAsync();

            return View(modelo);
        }


        [HttpGet]
        public async Task<IActionResult> ExportarExcel()
        {
            var modelo =
                await _reportesVentas
                    .ObtenerResumenAsync();

            var archivo =
                _reportesExport
                    .GenerarExcel(modelo);

            return File(
                archivo,
                TipoExcel,
                NombreArchivo(
                    "xlsx"));
        }


        [HttpGet]
        public async Task<IActionResult> ExportarPdf()
        {
            var modelo =
                await _reportesVentas
                    .ObtenerResumenAsync();

            var archivo =
                _reportesExport
                    .GenerarPdf(modelo);

            return File(
                archivo,
                TipoPdf,
                NombreArchivo(
                    "pdf"));
        }


        private static string NombreArchivo(
            string extension)
        {
            return
                $"Control_Ventas_Ingresos_{DateTime.Now:yyyyMMdd}.{extension}";
        }
    }
}
