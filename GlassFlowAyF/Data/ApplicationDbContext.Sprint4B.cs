using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Data
{
    /// <summary>
    /// Sprint 4B – Módulo 20 (seguimiento y control de proyectos) y apoyo al Módulo 22.
    /// </summary>
    public partial class ApplicationDbContext
    {
        public DbSet<HistorialEstadoProyecto> HistorialEstadosProyecto => Set<HistorialEstadoProyecto>();
        public DbSet<ConfigPlazoEstado> ConfigPlazosEstado => Set<ConfigPlazoEstado>();
        public DbSet<AlertaRetraso> AlertasRetraso => Set<AlertaRetraso>();

        private static void ConfigurarSprint4B(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistorialEstadoProyecto>(e =>
            {
                e.HasOne(x => x.SolicitudCotizacion).WithMany()
                    .HasForeignKey(x => x.SolicitudCotizacionId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.SolicitudCotizacionId, x.FechaCambio });
            });

            modelBuilder.Entity<ConfigPlazoEstado>(e =>
            {
                e.HasIndex(x => x.Estado).IsUnique();
            });

            modelBuilder.Entity<AlertaRetraso>(e =>
            {
                e.HasOne(x => x.SolicitudCotizacion).WithMany()
                    .HasForeignKey(x => x.SolicitudCotizacionId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.SolicitudCotizacionId, x.Estado, x.FechaInicioEstado })
                    .IsUnique();
                e.HasIndex(x => new { x.EstadoAlerta, x.FechaDeteccion });
            });
        }

        // =========================================================
        // TRAZABILIDAD AUTOMÁTICA DE CAMBIOS DE ESTADO
        // Cualquier modulo que cambie SolicitudCotizacion.Estado queda registrado.
        // =========================================================

        public override int SaveChanges() => SaveChanges(true);

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            RegistrarCambiosDeEstado();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            SaveChangesAsync(true, cancellationToken);

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            RegistrarCambiosDeEstado();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void RegistrarCambiosDeEstado()
        {
            var cambios = ChangeTracker.Entries<SolicitudCotizacion>()
                .Where(e => e.State == EntityState.Modified &&
                            e.Property(p => p.Estado).IsModified)
                .ToList();

            if (cambios.Count == 0) return;

            var usuario = UsuarioActual();

            foreach (var cambio in cambios)
            {
                var anterior = cambio.Property(p => p.Estado).OriginalValue;
                var nuevo = cambio.Property(p => p.Estado).CurrentValue;

                if (string.Equals(anterior, nuevo, StringComparison.Ordinal)) continue;

                HistorialEstadosProyecto.Add(new HistorialEstadoProyecto
                {
                    SolicitudCotizacionId = cambio.Entity.Id,
                    EstadoAnterior = string.IsNullOrWhiteSpace(anterior) ? null : anterior,
                    EstadoNuevo = nuevo,
                    FechaCambio = DateTime.Now,
                    Usuario = usuario,
                    Origen = "Cambio de estado"
                });

                var activas = AlertasRetraso
                    .Where(a => a.SolicitudCotizacionId == cambio.Entity.Id &&
                                a.EstadoAlerta == "Activa")
                    .ToList();

                foreach (var alerta in activas)
                {
                    alerta.EstadoAlerta = "Resuelta";
                    alerta.FechaResolucion = DateTime.Now;
                    alerta.ResueltaPor = usuario;
                }
            }
        }

        private string UsuarioActual()
        {
            var usuario = _httpContextAccessor?.HttpContext?.User;
            var nombre = usuario?.Identity?.Name;
            if (string.IsNullOrWhiteSpace(nombre))
            {
                nombre = usuario?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            }

            return string.IsNullOrWhiteSpace(nombre)
                ? "Sistema"
                : (nombre.Length > 120 ? nombre[..120] : nombre);
        }
    }
}
