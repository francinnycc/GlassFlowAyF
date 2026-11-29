using System.Reflection;
using GlassFlowAyF.Controllers;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GlassFlowAyF.Tests
{
    public class DashboardAdminTests
    {
        [Fact]
        public void Dashboard_exige_rol_administrador()
        {
            var metodo =
                typeof(HomeController)
                    .GetMethod(
                        nameof(HomeController.Admin));

            var atributo =
                metodo!
                    .GetCustomAttribute<AuthorizeAttribute>();

            Assert.NotNull(atributo);
            Assert.Equal(
                "Administrador",
                atributo!.Roles);
        }


        [Fact]
        public async Task Dashboard_calcula_indicadores_y_series_reales()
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
                    NumeroOrden = "ORD-DASH-001",
                    MetodoPago = "SINPE Móvil",
                    Estado = "Finalizada",
                    Total = 2400m,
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
                    NumeroFactura = "FAC-DASH-001",
                    Subtotal = 2123.89m,
                    Impuesto = 276.11m,
                    Descuento = 0m,
                    Total = 2400m,
                    Estado = "Emitida"
                });

            await ctx.SaveChangesAsync();

            var modelo =
                await new DashboardAdminService(ctx)
                    .ObtenerAsync();

            Assert.Equal(
                2400m,
                modelo.TotalVentas);

            Assert.Equal(
                2400m,
                modelo.VentasDelMes);

            Assert.Equal(
                2400m,
                modelo.IngresosFacturados);

            Assert.Equal(
                2,
                modelo.TotalSolicitudes);

            Assert.Equal(
                6,
                modelo.Meses.Count);

            Assert.Equal(
                6,
                modelo.VentasPorMes.Count);

            Assert.Equal(
                6,
                modelo.IngresosPorMes.Count);

            Assert.NotEmpty(
                modelo.SolicitudesPorEstado);

            Assert.Single(
                modelo.IngresosPorMetodoPago);

            Assert.NotEmpty(
                modelo.SolicitudesRecientes);
        }
    }
}
