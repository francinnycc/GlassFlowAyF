using System.Text;
using GlassFlowAyF.Controllers;
using GlassFlowAyF.Services;
using GlassFlowAyF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GlassFlowAyF.Tests
{
    public class ReportesExportTests
    {
        [Fact]
        public void Excel_genera_archivo_xlsx_valido()
        {
            var bytes =
                new ReportesExportService()
                    .GenerarExcel(
                        new ReportesVentasViewModel
                        {
                            TotalVentas = 100m
                        });

            Assert.True(
                bytes.Length > 0);

            Assert.Equal(
                (byte)'P',
                bytes[0]);

            Assert.Equal(
                (byte)'K',
                bytes[1]);
        }


        [Fact]
        public void Pdf_genera_archivo_pdf_valido()
        {
            var bytes =
                new ReportesExportService()
                    .GenerarPdf(
                        new ReportesVentasViewModel
                        {
                            TotalVentas = 100m
                        });

            Assert.True(
                bytes.Length > 0);

            Assert.Equal(
                "%PDF",
                Encoding.ASCII.GetString(
                    bytes,
                    0,
                    4));
        }


        [Fact]
        public async Task Controlador_devuelve_archivos_descargables()
        {
            using var db =
                new TestDb();

            using var ctx =
                db.NuevoContexto();

            var controlador =
                new ReportesController(
                    new ReportesVentasService(ctx),
                    new ReportesExportService());

            var excel =
                Assert.IsType<FileContentResult>(
                    await controlador.ExportarExcel());

            Assert.Equal(
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                excel.ContentType);

            Assert.EndsWith(
                ".xlsx",
                excel.FileDownloadName);

            Assert.True(
                excel.FileContents.Length > 0);

            var pdf =
                Assert.IsType<FileContentResult>(
                    await controlador.ExportarPdf());

            Assert.Equal(
                "application/pdf",
                pdf.ContentType);

            Assert.EndsWith(
                ".pdf",
                pdf.FileDownloadName);

            Assert.True(
                pdf.FileContents.Length > 0);
        }
    }
}
