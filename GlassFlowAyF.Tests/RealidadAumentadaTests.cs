using GlassFlowAyF.Controllers;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace GlassFlowAyF.Tests;

public class RealidadAumentadaTests
{
    private sealed class Entorno : IWebHostEnvironment, IDisposable
    {
        public string WebRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "glassflow-tests-" + Guid.NewGuid());
        public string ApplicationName { get; set; } = "GlassFlowAyF";
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public Entorno() { Directory.CreateDirectory(Path.Combine(WebRootPath, "models")); File.WriteAllBytes(Path.Combine(WebRootPath, "models/demo.glb"), [1]); }
        public void Dispose() { Directory.Delete(WebRootPath, true); }
    }
    [Fact]
    public async Task ClienteNoPuedeVerNiIniciarSolicitudAjena()
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.OtroClienteId, "Cliente");
        Assert.IsType<NotFoundResult>(await c.Visualizar(datos.SolicitudId));
        Assert.IsType<NotFoundResult>(await c.Iniciar(datos.SolicitudId));
        Assert.Empty(await db.SesionesRA.ToListAsync());
    }
    [Fact]
    public async Task SinPropuestaNoIniciaYExplicaMotivo()
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.ClienteId, "Cliente");
        Assert.IsType<ViewResult>(await c.Visualizar(datos.SolicitudId));
        Assert.Contains("propuesta visual", (string)c.ViewBag.Error);
        Assert.IsType<BadRequestObjectResult>(await c.Iniciar(datos.SolicitudId));
    }
    [Fact]
    public async Task ModeloAusenteBloqueaSesion()
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        db.PropuestasVisuales.Add(new PropuestaVisual { SolicitudCotizacionId = datos.SolicitudId, Titulo = "Ventana", Descripcion = "Demo", CreadaPor = "admin", Modelo3DUrl = "/models/ausente.glb" });
        await db.SaveChangesAsync();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.ClienteId, "Cliente");
        await c.Visualizar(datos.SolicitudId);
        Assert.Contains("modelo 3D", (string)c.ViewBag.Error);
        Assert.IsType<BadRequestObjectResult>(await c.Iniciar(datos.SolicitudId));
    }
    [Fact]
    public async Task SesionCompletaNoSeReabreNiLaModificaOtroCliente()
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        db.PropuestasVisuales.Add(new PropuestaVisual { SolicitudCotizacionId = datos.SolicitudId, Titulo = "Ventana", Descripcion = "Demo", CreadaPor = "admin", Modelo3DUrl = "/models/demo.glb" });
        await db.SaveChangesAsync();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.ClienteId, "Cliente");
        Assert.IsType<JsonResult>(await c.Iniciar(datos.SolicitudId));
        var id = await db.SesionesRA.Select(x => x.Id).SingleAsync();
        var otro = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.OtroClienteId, "Cliente");
        await otro.Actualizar(id, "Completada", null);
        Assert.Equal("Activa", (await db.SesionesRA.AsNoTracking().SingleAsync()).Estado);
        await c.Actualizar(id, "Completada", "Negro mate");
        await c.Actualizar(id, "Interrumpida", null);
        await c.Actualizar(id, "Activa", null);
        var sesion = await db.SesionesRA.AsNoTracking().SingleAsync();
        Assert.Equal("Completada", sesion.Estado);
        Assert.Equal("Negro mate", sesion.Variante);
        Assert.NotNull(sesion.FinUtc);
    }
    [Fact]
    public async Task HistorialRecuperaAbandonoSinBeacon()
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        var propuesta = new PropuestaVisual { SolicitudCotizacionId = datos.SolicitudId, Titulo = "Ventana", Descripcion = "Demo", CreadaPor = "admin" };
        db.PropuestasVisuales.Add(propuesta); await db.SaveChangesAsync();
        db.SesionesRA.Add(new SesionRA { SolicitudCotizacionId = datos.SolicitudId, PropuestaVisualId = propuesta.Id, UsuarioId = datos.ClienteId, UltimaActividadUtc = DateTime.UtcNow.AddMinutes(-3) });
        await db.SaveChangesAsync();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.AdminId, "Administrador");
        var result = Assert.IsType<ViewResult>(await c.Historial());
        Assert.Equal("Interrumpida", Assert.IsType<List<SesionRA>>(result.Model).Single().Estado);
    }
    [Theory]
    [InlineData("../../secreto.glb")]
    [InlineData("https://example.com/model.glb")]
    [InlineData("/models/ausente.glb")]
    public async Task ConfiguracionRechazaRutasNoPublicadas(string ruta)
    {
        using var datos = new TestDb(); using var db = datos.NuevoContexto(); using var env = new Entorno();
        var c = TestDb.ConUsuario(new RealidadAumentadaController(db, env), datos.AdminId, "Administrador");
        Assert.IsType<BadRequestObjectResult>(await c.Configurar(1, ruta));
    }
}
