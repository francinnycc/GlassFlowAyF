using GlassFlowAyF.Models;
using Microsoft.EntityFrameworkCore;
namespace GlassFlowAyF.Data;
public partial class ApplicationDbContext
{
    public DbSet<SesionRA> SesionesRA => Set<SesionRA>();
    private static void ConfigurarModulo21(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SesionRA>(e => {
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SolicitudCotizacion).WithMany().HasForeignKey(x => x.SolicitudCotizacionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.PropuestaVisual).WithMany().HasForeignKey(x => x.PropuestaVisualId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.InicioUtc);
            e.HasIndex(x => new { x.Estado, x.UltimaActividadUtc });
        });
    }
}
