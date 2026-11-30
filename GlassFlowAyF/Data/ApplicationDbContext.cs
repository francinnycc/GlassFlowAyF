using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using GlassFlowAyF.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public DbSet<ValidacionTecnica> ValidacionesTecnicas => Set<ValidacionTecnica>();
        public DbSet<RevisionFotografia> RevisionesFotografias => Set<RevisionFotografia>();
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor? http = null)
            : base(options)
        {
            _http = http;
        }


        public DbSet<OptimizacionMaterial> OptimizacionesMaterial => Set<OptimizacionMaterial>();
        public DbSet<ConfiguracionAR> ConfiguracionesAR => Set<ConfiguracionAR>();
        public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
        public DbSet<EgresoFinanciero> EgresosFinancieros => Set<EgresoFinanciero>();
        public DbSet<CierreFinanciero> CierresFinancieros => Set<CierreFinanciero>();
        private readonly IHttpContextAccessor? _http;
        public DbSet<HistorialEstadoProyecto> HistorialEstadosProyecto => Set<HistorialEstadoProyecto>();

        private void RegistrarCambiosEstado()
        {
            ChangeTracker.DetectChanges();
            var cambios = ChangeTracker.Entries().Where(e => e.State == EntityState.Modified &&
                (e.Entity is SolicitudCotizacion or Cotizacion or Compra or OrdenProduccion or TrabajoInstalacion or VisitaTecnica or DisenoIA)).ToList();
            foreach (var e in cambios)
            {
                var campo = e.Property(e.Entity is DisenoIA ? "EstadoRevision" : "Estado");
                if (!campo.IsModified || Equals(campo.OriginalValue, campo.CurrentValue)) continue;
                HistorialEstadosProyecto.Add(new HistorialEstadoProyecto
                {
                    Entidad = e.Metadata.ClrType.Name,
                    RegistroId = (int)e.Property("Id").CurrentValue!,
                    Anterior = campo.OriginalValue?.ToString() ?? "",
                    Nuevo = campo.CurrentValue?.ToString() ?? "",
                    UsuarioId = _http?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ""
                });
            }
        }
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            RegistrarCambiosEstado();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            RegistrarCambiosEstado();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public DbSet<Producto> Productos
            => Set<Producto>();

        public DbSet<Material> Materiales
            => Set<Material>();

        public DbSet<ProductoMaterial> ProductoMateriales
            => Set<ProductoMaterial>();

        public DbSet<SolicitudCotizacion>
            SolicitudesCotizacion
                => Set<SolicitudCotizacion>();

        public DbSet<HistorialMedida>
            HistorialMedidas
                => Set<HistorialMedida>();

        public DbSet<SolicitudFotografia>
            SolicitudFotografias
                => Set<SolicitudFotografia>();

        public DbSet<VisitaTecnicaFotografia>
            VisitaTecnicaFotografias
            => Set<VisitaTecnicaFotografia>();

        public DbSet<VisitaTecnica>
            VisitasTecnicas
                => Set<VisitaTecnica>();

        public DbSet<TrabajoInstalacion>
            TrabajosInstalacion
                => Set<TrabajoInstalacion>();

        public DbSet<EvidenciaInstalacion> EvidenciasInstalacion => Set<EvidenciaInstalacion>();
        public DbSet<HistorialCierreInstalacion> HistorialCierresInstalacion => Set<HistorialCierreInstalacion>();

        public DbSet<Cotizacion>
            Cotizaciones
                => Set<Cotizacion>();

        public DbSet<Compra>
            Compras
                => Set<Compra>();

        public DbSet<Factura>
      Facturas
          => Set<Factura>();


        public DbSet<OrdenProduccion> OrdenesProduccion => Set<OrdenProduccion>();
        public DbSet<OrdenProduccionMaterial> OrdenesProduccionMateriales => Set<OrdenProduccionMaterial>();

        // =================================================
        // CONTACTO Y SOPORTE
        // =================================================

        public DbSet<SoporteSolicitud>
            SolicitudesSoporte
                => Set<SoporteSolicitud>();


        // DISEÑOS IA

        public DbSet<DisenoIA>
            DisenosIA
                => Set<DisenoIA>();


        public DbSet<DisenoIARevision> DisenosIARevisiones => Set<DisenoIARevision>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(
                modelBuilder);

            modelBuilder.Entity<EvidenciaInstalacion>()
                .HasOne(x => x.TrabajoInstalacion).WithMany(x => x.Evidencias)
                .HasForeignKey(x => x.TrabajoInstalacionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<HistorialCierreInstalacion>()
                .HasOne(x => x.TrabajoInstalacion).WithMany(x => x.HistorialCierre)
                .HasForeignKey(x => x.TrabajoInstalacionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EvidenciaInstalacion>().HasIndex(x => x.TrabajoInstalacionId);
            modelBuilder.Entity<HistorialCierreInstalacion>().HasIndex(x => new { x.TrabajoInstalacionId, x.Fecha });


            modelBuilder.Entity<OrdenProduccion>()
                .HasOne(x => x.Compra).WithOne()
                .HasForeignKey<OrdenProduccion>(x => x.CompraId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrdenProduccion>().HasIndex(x => x.CompraId).IsUnique();
            modelBuilder.Entity<OrdenProduccion>().HasIndex(x => x.NumeroOrden).IsUnique();
            modelBuilder.Entity<OrdenProduccionMaterial>()
                .HasOne(x => x.OrdenProduccion).WithMany(x => x.Materiales)
                .HasForeignKey(x => x.OrdenProduccionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<OrdenProduccionMaterial>()
                .HasOne(x => x.Material).WithMany()
                .HasForeignKey(x => x.MaterialId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrdenProduccionMaterial>()
                .HasIndex(x => new { x.OrdenProduccionId, x.MaterialId }).IsUnique();

            // =================================================
            // PRODUCTO - MATERIAL
            // =================================================

            modelBuilder
                .Entity<ProductoMaterial>()
                .HasKey(
                    pm =>
                        new
                        {
                            pm.ProductoId,
                            pm.MaterialId
                        });


            modelBuilder
                .Entity<ProductoMaterial>()

                .HasOne(
                    pm =>
                        pm.Producto)

                .WithMany(
                    p =>
                        p.ProductoMateriales)

                .HasForeignKey(
                    pm =>
                        pm.ProductoId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            modelBuilder
                .Entity<ProductoMaterial>()

                .HasOne(
                    pm =>
                        pm.Material)

                .WithMany(
                    m =>
                        m.ProductoMateriales)

                .HasForeignKey(
                    pm =>
                        pm.MaterialId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            // =================================================
            // SOLICITUD - PRODUCTO
            // =================================================

            modelBuilder
                .Entity<SolicitudCotizacion>()

                .HasOne(
                    s =>
                        s.Producto)

                .WithMany(
                    p =>
                        p.Solicitudes)

                .HasForeignKey(
                    s =>
                        s.ProductoId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // SOLICITUD - MATERIAL
            // =================================================

            modelBuilder
                .Entity<SolicitudCotizacion>()

                .HasOne(
                    s =>
                        s.Material)

                .WithMany(
                    m =>
                        m.Solicitudes)

                .HasForeignKey(
                    s =>
                        s.MaterialId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // SOLICITUD - FOTOGRAFÍAS
            // =================================================

            modelBuilder
                .Entity<SolicitudFotografia>()

                .HasOne(
                    f =>
                        f.SolicitudCotizacion)

                .WithMany(
                    s =>
                        s.Fotografias)

                .HasForeignKey(
                    f =>
                        f.SolicitudCotizacionId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            // =================================================
            // SOLICITUD - DISEÑOS IA
            // =================================================

            modelBuilder
                .Entity<DisenoIA>()

                .HasOne(
                    d =>
                        d.SolicitudCotizacion)

                .WithMany(
                    s =>
                        s.DisenosIA)

                .HasForeignKey(
                    d =>
                        d.SolicitudCotizacionId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            modelBuilder.Entity<DisenoIARevision>()
                .HasOne(r => r.DisenoIA)
                .WithMany(d => d.Revisiones)
                .HasForeignKey(r => r.DisenoIAId)
                .OnDelete(DeleteBehavior.Cascade);

            // =================================================
            // FOTO BASE - DISEÑO IA
            // =================================================

            modelBuilder
                .Entity<DisenoIA>()

                .HasOne(
                    d =>
                        d.FotografiaBase)

                .WithMany()

                .HasForeignKey(
                    d =>
                        d.FotografiaBaseId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // SOLICITUD - COTIZACIONES
            // =================================================

            modelBuilder
                .Entity<Cotizacion>()

                .HasOne(
                    c =>
                        c.SolicitudCotizacion)

                .WithMany(
                    s =>
                        s.Cotizaciones)

                .HasForeignKey(
                    c =>
                        c.SolicitudCotizacionId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            // =================================================
            // COTIZACIÓN - COMPRA 1:1
            // =================================================

            modelBuilder
                .Entity<Compra>()

                .HasOne(
                    c =>
                        c.Cotizacion)

                .WithOne(
                    c =>
                        c.Compra)

                .HasForeignKey<Compra>(
                    c =>
                        c.CotizacionId)

                .OnDelete(
                    DeleteBehavior.Restrict);


            modelBuilder
                .Entity<Compra>()

                .HasIndex(
                    c =>
                        c.CotizacionId)

                .IsUnique();


            // =================================================
            // CLIENTE - COMPRAS
            // =================================================

            modelBuilder
                .Entity<Compra>()

                .HasOne(
                    c =>
                        c.Cliente)

                .WithMany(
                    u =>
                        u.Compras)

                .HasForeignKey(
                    c =>
                        c.ClienteId)

                .OnDelete(
                    DeleteBehavior.Restrict);


            // =================================================
            // COMPRA - FACTURA
            // =================================================

            modelBuilder
                .Entity<Factura>()

                .HasOne(
                    f =>
                        f.Compra)

                .WithOne(
                    c =>
                        c.Factura)

                .HasForeignKey<Factura>(
                    f =>
                        f.CompraId)

                .OnDelete(
                    DeleteBehavior.Cascade);


            modelBuilder
                .Entity<Factura>()

                .HasIndex(
                    f =>
                        f.CompraId)

                .IsUnique();


            // =================================================
            // INSTALADOR - TRABAJOS
            // =================================================

            modelBuilder
                .Entity<TrabajoInstalacion>()

                .HasOne(
                    t =>
                        t.Instalador)

                .WithMany(
                    u =>
                        u.TrabajosAsignados)

                .HasForeignKey(
                    t =>
                        t.InstaladorId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // COMPRA - INSTALACIÓN
            // =================================================

            modelBuilder
                .Entity<TrabajoInstalacion>()

                .HasOne(
                    t =>
                        t.Compra)

                .WithOne(
                    c =>
                        c.TrabajoInstalacion)

                .HasForeignKey<
                    TrabajoInstalacion>(
                        t =>
                            t.CompraId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // SOLICITUD - INSTALACIÓN
            // =================================================

            modelBuilder
                .Entity<TrabajoInstalacion>()

                .HasOne(
                    t =>
                        t.SolicitudCotizacion)

                .WithMany()

                .HasForeignKey(
                    t =>
                        t.SolicitudCotizacionId)

                .OnDelete(
                    DeleteBehavior.SetNull);


            // =================================================
            // PRODUCTOS DEMO
            // =================================================

            modelBuilder
                .Entity<Producto>()
                .HasData(

                    new Producto
                    {
                        Id = 1,

                        Nombre =
                            "Puerta de baño corrediza",

                        Categoria =
                            "Divisiones de baño",

                        Descripcion =
                            "Sistema corredizo en vidrio templado para baño.",

                        PrecioBase =
                            185000m,

                        Activo =
                            true,

                        PermiteInstalacion =
                            true,

                        FechaCreacion =
                            new DateTime(
                                2026,
                                1,
                                1)
                    },


                    new Producto
                    {
                        Id = 2,

                        Nombre =
                            "Ventana corrediza en aluminio y vidrio",

                        Categoria =
                            "Ventanas",

                        Descripcion =
                            "Ventana corrediza fabricada a medida.",

                        PrecioBase =
                            95000m,

                        Activo =
                            true,

                        PermiteInstalacion =
                            true,

                        FechaCreacion =
                            new DateTime(
                                2026,
                                1,
                                1)
                    },


                    new Producto
                    {
                        Id = 3,

                        Nombre =
                            "Espejo personalizado",

                        Categoria =
                            "Espejos",

                        Descripcion =
                            "Espejo elaborado según las medidas del espacio.",

                        PrecioBase =
                            65000m,

                        Activo =
                            true,

                        PermiteInstalacion =
                            true,

                        FechaCreacion =
                            new DateTime(
                                2026,
                                1,
                                1)
                    },


                    new Producto
                    {
                        Id = 4,

                        Nombre =
                            "Baranda de vidrio templado",

                        Categoria =
                            "Barandas",

                        Descripcion =
                            "Baranda moderna en vidrio templado de seguridad.",

                        PrecioBase =
                            190000m,

                        Activo =
                            true,

                        PermiteInstalacion =
                            true,

                        FechaCreacion =
                            new DateTime(
                                2026,
                                1,
                                1)
                    }
                );


            // =================================================
            // MATERIALES DEMO
            // =================================================

            modelBuilder
                .Entity<Material>()
                .HasData(

                    new Material
                    {
                        Id = 1,

                        Nombre =
                            "Vidrio templado claro 10 mm",

                        Tipo =
                            "Vidrio templado",

                        Color =
                            "Transparente",

                        Perfil =
                            "Aluminio negro",

                        Acabado =
                            "Brillante",

                        Grosor =
                            10m,

                        PrecioAdicional =
                            0m,

                        Activo =
                            true
                    },


                    new Material
                    {
                        Id = 2,

                        Nombre =
                            "Vidrio templado bronce 10 mm",

                        Tipo =
                            "Vidrio templado",

                        Color =
                            "Bronce",

                        Perfil =
                            "Aluminio negro",

                        Acabado =
                            "Brillante",

                        Grosor =
                            10m,

                        PrecioAdicional =
                            25000m,

                        Activo =
                            true
                    },


                    new Material
                    {
                        Id = 3,

                        Nombre =
                            "Vidrio laminado 12 mm",

                        Tipo =
                            "Vidrio laminado",

                        Color =
                            "Transparente",

                        Perfil =
                            "Aluminio natural",

                        Acabado =
                            "Natural",

                        Grosor =
                            12m,

                        PrecioAdicional =
                            35000m,

                        Activo =
                            true
                    },


                    new Material
                    {
                        Id = 4,

                        Nombre =
                            "Vidrio esmerilado 8 mm",

                        Tipo =
                            "Vidrio templado",

                        Color =
                            "Esmerilado",

                        Perfil =
                            "Aluminio negro",

                        Acabado =
                            "Mate",

                        Grosor =
                            8m,

                        PrecioAdicional =
                            30000m,

                        Activo =
                            true
                    }
                );


            // =================================================
            // PRODUCTO - MATERIAL DEMO
            // =================================================

            modelBuilder
                .Entity<ProductoMaterial>()
                .HasData(

                    new ProductoMaterial
                    {
                        ProductoId = 1,
                        MaterialId = 1
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 1,
                        MaterialId = 2
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 1,
                        MaterialId = 4
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 2,
                        MaterialId = 1
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 2,
                        MaterialId = 2
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 2,
                        MaterialId = 3
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 3,
                        MaterialId = 1
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 3,
                        MaterialId = 4
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 4,
                        MaterialId = 1
                    },

                    new ProductoMaterial
                    {
                        ProductoId = 4,
                        MaterialId = 3
                    }
                );
        }
    }
}
