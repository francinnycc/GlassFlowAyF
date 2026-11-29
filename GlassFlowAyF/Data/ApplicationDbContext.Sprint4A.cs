using GlassFlowAyF.Models;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Data;

// Sprint 4 – Persona A: Módulo 19 (checklist y evidencias) y Módulo 22 HU-01..03 (cálculo de materiales)
public partial class ApplicationDbContext
{
    public DbSet<InstalacionEtapa> InstalacionEtapas => Set<InstalacionEtapa>();
    public DbSet<InstalacionEvidencia> InstalacionEvidencias => Set<InstalacionEvidencia>();
    public DbSet<AnalisisMaterial> AnalisisMateriales => Set<AnalisisMaterial>();

    private static void ConfigurarSprint4A(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InstalacionEtapa>(e =>
        {
            e.HasOne(x => x.TrabajoInstalacion).WithMany(t => t.Etapas)
                .HasForeignKey(x => x.TrabajoInstalacionId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.TrabajoInstalacionId, x.Clave }).IsUnique();
        });

        modelBuilder.Entity<InstalacionEvidencia>(e =>
        {
            e.HasOne(x => x.TrabajoInstalacion).WithMany(t => t.Evidencias)
                .HasForeignKey(x => x.TrabajoInstalacionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AnalisisMaterial>(e =>
        {
            e.HasOne(x => x.SolicitudCotizacion).WithMany()
                .HasForeignKey(x => x.SolicitudCotizacionId).OnDelete(DeleteBehavior.Cascade);
            // Una sola fila de análisis por solicitud
            e.HasIndex(x => x.SolicitudCotizacionId).IsUnique();
        });
    }
}
