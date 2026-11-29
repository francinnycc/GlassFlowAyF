using GlassFlowAyF.Controllers;
using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using GlassFlowAyF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GlassFlowAyF.Tests;

public class Sprint4BTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private SeguimientoController Seguimiento(
        ApplicationDbContext ctx, string usuarioId, string rol) =>
        TestDb.ConUsuario(
            new SeguimientoController(ctx, new SeguimientoProyectoService(ctx), TestDb.UserManager(ctx)),
            usuarioId, rol);

    private OptimizacionController Optimizacion(
        ApplicationDbContext ctx, string usuarioId, string rol) =>
        TestDb.ConUsuario(new OptimizacionController(ctx), usuarioId, rol);

    private (int Propia, int Ajena) CrearCompras(ApplicationDbContext ctx)
    {
        var solicitudAjena = new SolicitudCotizacion
        {
            NombreCliente = "Otro Cliente",
            Correo = TestDb.CorreoOtro,
            Telefono = "88888889",
            ProductoId = 1,
            TipoProducto = "Ventana",
            Ancho = 1m,
            Alto = 1m,
            Cantidad = 1,
            UnidadMedida = "m",
            Estado = "En revisión"
        };
        ctx.SolicitudesCotizacion.Add(solicitudAjena);
        ctx.SaveChanges();

        var cotizacionPropia = ctx.Cotizaciones.Single(c => c.SolicitudCotizacionId == _db.SolicitudId);
        var cotizacionAjena = new Cotizacion
        {
            SolicitudCotizacionId = solicitudAjena.Id,
            CostoMateriales = 100,
            ManoObra = 50,
            CostoInstalacion = 25,
            OtrosCostos = 0,
            Subtotal = 175,
            PorcentajeImpuesto = 13,
            Impuesto = 22.75m,
            Descuento = 0,
            Total = 197.75m,
            Estado = EstadosRevision.CotPendiente,
            Condiciones = "Contado",
            FechaVencimiento = DateTime.Today.AddDays(10)
        };
        ctx.Cotizaciones.Add(cotizacionAjena);
        ctx.SaveChanges();

        var propia = new Compra
        {
            CotizacionId = cotizacionPropia.Id,
            ClienteId = _db.ClienteId,
            NumeroOrden = "OC-CLIENTE",
            MetodoPago = "SINPE",
            Estado = "Pagada",
            Total = 900,
            FechaPago = DateTime.Now
        };
        var ajena = new Compra
        {
            CotizacionId = cotizacionAjena.Id,
            ClienteId = _db.OtroClienteId,
            NumeroOrden = "OC-OTRO",
            MetodoPago = "SINPE",
            Estado = "Pendiente de pago",
            Total = 197.75m
        };
        ctx.Compras.AddRange(propia, ajena);
        ctx.SaveChanges();

        return (propia.Id, ajena.Id);
    }

    [Fact]
    public async Task HU02001_IndexAdmin_MuestraProyectosConEstadoActual()
    {
        using var ctx = _db.NuevoContexto();

        var vista = Assert.IsType<ViewResult>(
            await Seguimiento(ctx, _db.AdminId, "Administrador").Index());
        var proyectos = Assert.IsType<List<SolicitudCotizacion>>(vista.Model);

        Assert.Equal(2, proyectos.Count);
        Assert.Contains(proyectos, p => p.Estado == "Cotizado");
        Assert.Contains(proyectos, p => p.Estado == "En revisión");
    }

    [Fact]
    public async Task HU02001_Detalle_MuestraEstadoActualYEtapas()
    {
        using var ctx = _db.NuevoContexto();

        var vista = Assert.IsType<ViewResult>(
            await Seguimiento(ctx, _db.AdminId, "Administrador").Detalle(_db.SolicitudId));
        var modelo = Assert.IsType<DetalleProyectoViewModel>(vista.Model);

        Assert.Equal("Cotizado", modelo.EstadoActual);
        Assert.Equal("Cotizado", modelo.Etapas[modelo.IndiceActual]);
    }

    [Fact]
    public async Task HU02001_DetalleInexistente_RedirigeConError()
    {
        using var ctx = _db.NuevoContexto();
        var controller = Seguimiento(ctx, _db.AdminId, "Administrador");

        var resultado = await controller.Detalle(9999);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(SeguimientoController.Index), redirect.ActionName);
        Assert.Equal("El proyecto solicitado no existe.", controller.TempData["Error"]);
    }

    [Fact]
    public async Task HU02002_CambioValido_AvanzaYRegistraHistorial()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        var resultado = await servicio.CambiarEstadoAsync(
            _db.SolicitudSinPropuestaId, "Pendiente de información");

        Assert.True(resultado.Exito, resultado.Error);
        var solicitud = await ctx.SolicitudesCotizacion.AsNoTracking()
            .SingleAsync(s => s.Id == _db.SolicitudSinPropuestaId);
        Assert.Equal("Pendiente de información", solicitud.Estado);

        var historial = await ctx.HistorialEstadosProyecto.AsNoTracking()
            .Where(h => h.SolicitudCotizacionId == _db.SolicitudSinPropuestaId)
            .ToListAsync();
        var registro = Assert.Single(historial);
        Assert.Equal("En revisión", registro.EstadoAnterior);
        Assert.Equal("Pendiente de información", registro.EstadoNuevo);
    }

    [Fact]
    public async Task HU02002_CambioSinEstado_MuestraMensajeYNoCambia()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        var resultado = await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "   ");

        Assert.False(resultado.Exito);
        Assert.Equal(EstadosProyecto.MensajeEstadoObligatorio, resultado.Error);
        Assert.Equal("En revisión", (await ctx.SolicitudesCotizacion.AsNoTracking()
            .SingleAsync(s => s.Id == _db.SolicitudSinPropuestaId)).Estado);
    }

    [Fact]
    public async Task HU02002_CambioSaltaEtapa_NoCambiaElEstado()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        var resultado = await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "Cotizado");

        Assert.False(resultado.Exito);
        Assert.Equal(EstadosProyecto.MensajeTransicionInvalida, resultado.Error);
        Assert.Equal("En revisión", (await ctx.SolicitudesCotizacion.AsNoTracking()
            .SingleAsync(s => s.Id == _db.SolicitudSinPropuestaId)).Estado);
    }

    [Fact]
    public async Task HU02003_MisPedidos_SoloMuestraLosPedidosDelCliente()
    {
        using var ctx = _db.NuevoContexto();
        var (propiaId, _) = CrearCompras(ctx);

        var vista = Assert.IsType<ViewResult>(
            await Seguimiento(ctx, _db.ClienteId, "Cliente").MisPedidos());
        var pedidos = Assert.IsType<List<PedidoClienteViewModel>>(vista.Model);

        var pedido = Assert.Single(pedidos);
        Assert.Equal(propiaId, pedido.Id);
    }

    [Fact]
    public async Task HU02003_PedidoPropio_MuestraEtapasYProgreso()
    {
        using var ctx = _db.NuevoContexto();
        var (propiaId, _) = CrearCompras(ctx);

        var vista = Assert.IsType<ViewResult>(
            await Seguimiento(ctx, _db.ClienteId, "Cliente").Pedido(propiaId));
        var pedido = Assert.IsType<PedidoClienteViewModel>(vista.Model);

        Assert.Equal(propiaId, pedido.Id);
        Assert.Equal(7, pedido.Etapas.Count);
        Assert.True(pedido.Progreso > 0);
    }

    [Fact]
    public async Task HU02003_PedidoAjeno_DevuelveForbid()
    {
        using var ctx = _db.NuevoContexto();
        var (_, ajenaId) = CrearCompras(ctx);

        var resultado = await Seguimiento(ctx, _db.ClienteId, "Cliente").Pedido(ajenaId);

        Assert.IsType<ForbidResult>(resultado);
    }

    [Fact]
    public async Task HU02004_CadaCambioDeEstado_QuedaRegistradoEnElHistorial()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "Pendiente de información");
        await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "Visita programada");

        var historial = await ctx.HistorialEstadosProyecto.AsNoTracking()
            .Where(h => h.SolicitudCotizacionId == _db.SolicitudSinPropuestaId)
            .OrderBy(h => h.Id)
            .ToListAsync();

        Assert.Equal(2, historial.Count);
        Assert.Equal("Pendiente de información", historial[0].EstadoNuevo);
        Assert.Equal("Visita programada", historial[1].EstadoNuevo);
        Assert.Equal("Pendiente de información", historial[1].EstadoAnterior);
    }

    [Fact]
    public async Task HU02004_HistorialDelControlador_EstaOrdenado()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);
        await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "Pendiente de información");
        await servicio.CambiarEstadoAsync(_db.SolicitudSinPropuestaId, "Visita programada");

        var controller = Seguimiento(ctx, _db.AdminId, "Administrador");
        var vista = Assert.IsType<ViewResult>(await controller.Historial(_db.SolicitudSinPropuestaId));
        var historial = Assert.IsType<List<HistorialEstadoProyecto>>(vista.Model);

        Assert.Equal(2, historial.Count);
        Assert.Equal("Pendiente de información", historial[0].EstadoNuevo);
        Assert.Equal("Visita programada", historial[1].EstadoNuevo);
    }

    [Fact]
    public async Task HU02004_HistorialInexistente_RedirigeConError()
    {
        using var ctx = _db.NuevoContexto();
        var controller = Seguimiento(ctx, _db.AdminId, "Administrador");

        var resultado = await controller.Historial(9999);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(SeguimientoController.Index), redirect.ActionName);
        Assert.Equal("El proyecto solicitado no existe.", controller.TempData["Error"]);
    }

    [Fact]
    public async Task HU02005_SinPlazosConfigurados_NoGeneraAlertas()
    {
        using var ctx = _db.NuevoContexto();

        var resultado = await new SeguimientoProyectoService(ctx).DetectarAlertasAsync();

        Assert.False(resultado.HayConfig);
        Assert.Equal(0, resultado.Generadas);
        Assert.Empty(ctx.AlertasRetraso);
    }

    [Fact]
    public async Task HU02005_ProyectoFueraDePlazo_GeneraAlertaActiva()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        var solicitud = await ctx.SolicitudesCotizacion.SingleAsync(s => s.Id == _db.SolicitudId);
        solicitud.FechaSolicitud = DateTime.Now.AddHours(-3);
        await ctx.SaveChangesAsync();

        var plazo = await servicio.GuardarPlazoAsync(new ConfigPlazoEstado
        {
            Estado = "Cotizado",
            HorasMaximas = 1,
            Activo = true
        });
        Assert.True(plazo.Exito, plazo.Error);

        var deteccion = await servicio.DetectarAlertasAsync();
        Assert.True(deteccion.HayConfig);
        Assert.Equal(1, deteccion.Generadas);

        var alerta = Assert.Single(ctx.AlertasRetraso.AsNoTracking().ToList());
        Assert.Equal("Cotizado", alerta.Estado);
        Assert.True(alerta.HorasTranscurridas > 1);
        Assert.Equal("Activa", alerta.EstadoAlerta);
    }

    [Fact]
    public async Task HU02005_GuardarYAlternarPlazo_DesactivaLaConfiguracion()
    {
        using var ctx = _db.NuevoContexto();
        var servicio = new SeguimientoProyectoService(ctx);

        var guardado = await servicio.GuardarPlazoAsync(new ConfigPlazoEstado
        {
            Estado = "Instalado",
            HorasMaximas = 72
        });
        Assert.True(guardado.Exito, guardado.Error);

        var plazo = await ctx.ConfigPlazosEstado.SingleAsync();
        var alternado = await servicio.AlternarPlazoAsync(plazo.Id);

        Assert.True(alternado.Exito, alternado.Error);
        Assert.False((await ctx.ConfigPlazosEstado.AsNoTracking().SingleAsync()).Activo);

        var invalido = await servicio.GuardarPlazoAsync(new ConfigPlazoEstado
        {
            Estado = "Finalizado",
            HorasMaximas = 0
        });
        Assert.False(invalido.Exito);
        Assert.Contains("8760", invalido.Error);
    }

    [Fact]
    public async Task HU02204_ResumenSinCoincidencias_IndicaQueNoHayProyectos()
    {
        using var ctx = _db.NuevoContexto();

        var vista = Assert.IsType<ViewResult>(await Optimizacion(ctx, _db.AdminId, "Administrador")
            .Resumen(new FiltroViewModel { Buscar = "NO_EXISTE" }));
        var modelo = Assert.IsType<ResumenConsumoViewModel>(vista.Model);

        Assert.False(modelo.TieneProyectos);
        Assert.Empty(modelo.Proyectos);
    }

    [Fact]
    public async Task HU02204_ResumenConDatos_MuestraCantidadesEstimadas()
    {
        using var ctx = _db.NuevoContexto();

        var vista = Assert.IsType<ViewResult>(await Optimizacion(ctx, _db.AdminId, "Administrador")
            .Resumen(new FiltroViewModel { Buscar = $"#{_db.SolicitudId}" }));
        var modelo = Assert.IsType<ResumenConsumoViewModel>(vista.Model);
        var proyecto = Assert.Single(modelo.Proyectos);

        Assert.False(proyecto.SinDatos);
        Assert.True(proyecto.LaminasNecesarias >= 1);
        Assert.True(proyecto.BarrasPerfil >= 1);
        Assert.True(proyecto.Materiales.Count >= 2);
        Assert.True(proyecto.PorcentajeDesperdicio >= 0);
    }

    [Fact]
    public async Task HU02204_ResumenSinMedidas_MuestraProyectoSinDatos()
    {
        using var ctx = _db.NuevoContexto();
        var solicitud = await ctx.SolicitudesCotizacion
            .SingleAsync(s => s.Id == _db.SolicitudSinPropuestaId);
        solicitud.Ancho = null;
        await ctx.SaveChangesAsync();

        var vista = Assert.IsType<ViewResult>(await Optimizacion(ctx, _db.AdminId, "Administrador")
            .Resumen(new FiltroViewModel { Buscar = $"#{solicitud.Id}" }));
        var modelo = Assert.IsType<ResumenConsumoViewModel>(vista.Model);
        var proyecto = Assert.Single(modelo.Proyectos);

        Assert.True(proyecto.SinDatos);
        Assert.Contains("ancho", proyecto.Motivo!.ToLowerInvariant());
    }

    [Fact]
    public async Task HU02205_ReporteSinAnalisis_RedirigeConError()
    {
        using var ctx = _db.NuevoContexto();
        var controller = Optimizacion(ctx, _db.AdminId, "Administrador");

        var resultado = await controller.Reporte(_db.SolicitudId);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(OptimizacionController.Detalle), redirect.ActionName);
        Assert.Contains("datos suficientes", controller.TempData["Error"]!.ToString()!.ToLowerInvariant());
    }

    [Fact]
    public async Task HU02205_ReporteConAnalisis_MuestraMaterialesYRecomendaciones()
    {
        using var ctx = _db.NuevoContexto();
        var controller = Optimizacion(ctx, _db.AdminId, "Administrador");

        Assert.IsType<RedirectToActionResult>(await controller.Calcular(_db.SolicitudId));
        Assert.IsType<RedirectToActionResult>(await controller.GenerarRecomendaciones(_db.SolicitudId));

        var vista = Assert.IsType<ViewResult>(await controller.Reporte(_db.SolicitudId));
        var modelo = Assert.IsType<ReporteOptimizacionViewModel>(vista.Model);

        Assert.NotEmpty(modelo.Materiales);
        Assert.NotEmpty(modelo.Recomendaciones);
        Assert.True(modelo.Analisis.LaminasNecesarias >= 1);
    }

    [Fact]
    public async Task HU02205_ExportarReporte_DevuelveArchivoExcel()
    {
        using var ctx = _db.NuevoContexto();
        var controller = Optimizacion(ctx, _db.AdminId, "Administrador");
        Assert.IsType<RedirectToActionResult>(await controller.Calcular(_db.SolicitudId));

        var resultado = await controller.ExportarReporte(_db.SolicitudId);

        var archivo = Assert.IsType<FileContentResult>(resultado);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", archivo.ContentType);
        Assert.True(archivo.FileContents.Length > 1000);
        Assert.Equal((byte)'P', archivo.FileContents[0]);
        Assert.Equal((byte)'K', archivo.FileContents[1]);
    }
}
