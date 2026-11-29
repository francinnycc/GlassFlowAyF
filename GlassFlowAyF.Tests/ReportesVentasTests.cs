using System.Reflection;
using GlassFlowAyF.Controllers;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GlassFlowAyF.Tests
{
    public class ReportesVentasTests
    {
        [Fact]
        public void Panel_de_reportes_exige_rol_administrador()
        {
            var atributo =
                typeof(ReportesController)
                    .GetCustomAttribute<AuthorizeAttribute>();

            Assert.NotNull(atributo);
            Assert.Equal(
                "Administrador",
                atributo!.Roles);
        }


        [Fact]
        public async Task Resumen_obtiene_indicadores_de_la_base_de_datos()
        {
            using var db =
                new TestDb();

            using var ctx =
                db.NuevoContexto();

            ctx.Compras.Add(
                new Compra
                {
                    CotizacionId = db.CotizacionId,
                    ClienteId = db.ClienteId,
                    NumeroOrden = "ORD-REPORTES-001",
                    MetodoPago = "SINPE Móvil",
                    Estado = "Finalizada",
                    Total = 1250.50m,
                    FechaCompra = DateTime.Now
                });

            await ctx.SaveChangesAsync();

            var compraId =
                await ctx.Compras
                    .Select(c =>
                        c.Id)
                    .SingleAsync();

            ctx.Facturas.Add(
                new Factura
                {
                    CompraId = compraId,
                    NumeroFactura = "FAC-REPORTES-001",
                    Subtotal = 1107.08m,
                    Impuesto = 143.42m,
                    Descuento = 0m,
                    Total = 1250.50m,
                    Estado = "Emitida"
                });

            await ctx.SaveChangesAsync();

            var resumen =
                await new ReportesVentasService(ctx)
                    .ObtenerResumenAsync();

            Assert.Equal(
                1250.50m,
                resumen.TotalVentas);

            Assert.Equal(
                1250.50m,
                resumen.IngresosFacturados);

            Assert.Equal(
                1250.50m,
                resumen.VentasDelMes);

            Assert.Equal(
                1,
                resumen.TotalPedidos);

            Assert.Equal(
                1,
                resumen.FacturasEmitidas);

            Assert.Equal(
                0,
                resumen.PedidosPendientesPago);

            Assert.Single(
                resumen.PorEstado);

            Assert.Single(
                resumen.PorMetodoPago);

            Assert.Equal(
                6,
                resumen.Meses.Count);

            Assert.Equal(
                6,
                resumen.VentasPorMes.Count);

            Assert.Equal(
                6,
                resumen.IngresosPorMes.Count);

            Assert.Equal(
                1250.50m,
                resumen.VentasPorMes.Last());

            Assert.Equal(
                1250.50m,
                resumen.TicketPromedio);

            Assert.Equal(
                143.42m,
                resumen.ImpuestosRecaudados);

            Assert.Equal(
                1,
                resumen.PedidosFacturados);

            Assert.Equal(
                0,
                resumen.PedidosSinFactura);

            Assert.Equal(
                3,
                resumen.PedidosPorRango.Count);

            Assert.Equal(
                1,
                resumen.PedidosPorRango[0].Cantidad);

            Assert.Single(
                resumen.FacturasPorEstado);

            Assert.Single(
                resumen.UltimasFacturas);
        }


        [Fact]
        public async Task Home_admin_carga_dashboard_gerencial()
        {
            using var db =
                new TestDb();

            using var ctx =
                db.NuevoContexto();

            var servicio =
                new DashboardAdminService(ctx);

            var controlador =
                TestDb.ConUsuario(
                    new HomeController(
                        ctx,
                        servicio),
                    db.AdminId,
                    "Administrador");

            var resultado =
                Assert.IsType<ViewResult>(
                    await controlador.Admin());

            Assert.NotNull(
                resultado);

            Assert.NotNull(
                controlador.ViewBag.Dashboard);
        }
    }
}
