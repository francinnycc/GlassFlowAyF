using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Services;
public static class RealidadAumentadaDemo
{
    public static async Task CrearAsync(WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("DemoRA:Enabled")) return;
        if (app.Environment.IsProduction()) throw new InvalidOperationException("DemoRA solo está permitido en Development o Staging.");
        using var scope = app.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        foreach (var rol in new[] { "Administrador", "Cotizador", "Cliente" })
        {
            var email = $"{rol.ToLowerInvariant()}@demo.glassflow.test";
            var password = app.Configuration[$"DemoRA:{rol}Password"] ?? throw new InvalidOperationException($"Falta DemoRA:{rol}Password");
            var user = await users.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser { UserName = email, Email = email, NombreCompleto = $"{rol} Demo RA", EmailConfirmed = true, Activo = true };
                var result = await users.CreateAsync(user, password);
                if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
                result = await users.AddToRoleAsync(user, rol);
                if (!result.Succeeded) throw new InvalidOperationException("No se pudo asignar el rol de demostración.");
            }
        }
        const string marca = "M21: ventana de demostración";
        if (await db.SolicitudesCotizacion.AnyAsync(x => x.Descripcion == marca)) return;
        var producto = new Producto { Nombre = "Ventana demo RA (1,2 × 1,2 m)", Categoria = "Demostración", Modelo3DUrl = "/models/ventana-demo.glb" };
        var solicitud = new SolicitudCotizacion { Producto = producto, TipoProducto = "Ventana", NombreCliente = "Cliente Demo RA", Correo = "cliente@demo.glassflow.test", Telefono = "00000000", Descripcion = marca, UbicacionInstalacion = "Sala", Ancho = 1.2m, Alto = 1.2m };
        db.PropuestasVisuales.Add(new PropuestaVisual { SolicitudCotizacion = solicitud, Titulo = "Ventana de demostración", Descripcion = "Modelo genérico con tres acabados; no es un diseño de fabricación.", CreadaPor = "DemoRA" });
        await db.SaveChangesAsync();
    }
}
