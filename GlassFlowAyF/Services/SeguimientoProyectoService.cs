using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using GlassFlowAyF.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Services
{
    /// <summary>
    /// Módulo 20: seguimiento y control de proyectos. Consulta siempre datos persistentes
    /// y delega la trazabilidad en ApplicationDbContext (registro automático al guardar).
    /// </summary>
    public class SeguimientoProyectoService : ISeguimientoProyectoService
    {
        private const string MensajeNoExiste = "El proyecto solicitado no existe.";

        private readonly ApplicationDbContext _db;

        public SeguimientoProyectoService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DetalleProyectoViewModel?> ObtenerProyectoAsync(int id)
        {
            var solicitud = await _db.SolicitudesCotizacion
                .AsNoTracking()
                .Include(s => s.Producto)
                .Include(s => s.Material)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null) return null;

            var historial = await ObtenerHistorialAsync(id);
            var alertas = await _db.AlertasRetraso
                .AsNoTracking()
                .Where(a => a.SolicitudCotizacionId == id)
                .OrderByDescending(a => a.FechaDeteccion)
                .ToListAsync();

            return new DetalleProyectoViewModel
            {
                Solicitud = solicitud,
                Historial = historial,
                Alertas = alertas
            };
        }

        public async Task<IReadOnlyList<HistorialEstadoProyecto>> ObtenerHistorialAsync(int id)
        {
            return await _db.HistorialEstadosProyecto
                .AsNoTracking()
                .Where(h => h.SolicitudCotizacionId == id)
                .OrderBy(h => h.FechaCambio)
                .ThenBy(h => h.Id)
                .ToListAsync();
        }

        public async Task<(bool Exito, string? Error)> CambiarEstadoAsync(
            int id, string? estado, string? usuario = null)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return (false, EstadosProyecto.MensajeEstadoObligatorio);

            var estadoNuevo = estado.Trim();

            var solicitud = await _db.SolicitudesCotizacion
                .Include(s => s.Cotizaciones)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null) return (false, MensajeNoExiste);

            if (!EstadosProyecto.EsTransicionValida(solicitud.Estado, estadoNuevo))
                return (false, EstadosProyecto.MensajeTransicionInvalida);

            if (EstadosProyecto.RequiereAprobacionCliente(estadoNuevo))
            {
                var aprobada = solicitud.Cotizaciones.Any(c =>
                    c.Estado == EstadosRevision.CotAprobada && c.Congelada);
                var tieneOrden = await _db.OrdenesPreliminares
                    .AnyAsync(o => o.SolicitudCotizacionId == id);

                if (!aprobada || !tieneOrden)
                    return (false, EstadosProyecto.MensajeSinPropuestaAprobada);
            }

            solicitud.Estado = estadoNuevo;
            await _db.SaveChangesAsync();

            return (true, null);
        }

        public async Task<IReadOnlyList<PedidoClienteViewModel>> ObtenerPedidosClienteAsync(
            string usuarioId, string? correo)
        {
            var pedidos = await ConsultarPedidos()
                .Where(c => c.ClienteId == usuarioId ||
                            (correo != null && c.Cotizacion!.SolicitudCotizacion!.Correo.ToLower() == correo.ToLower()))
                .OrderByDescending(c => c.FechaCompra)
                .ToListAsync();

            return pedidos.Select(MapsPedido).ToList();
        }

        public async Task<PedidoClienteViewModel?> ObtenerPedidoAsync(int pedidoId)
        {
            var pedido = await ConsultarPedidos().FirstOrDefaultAsync(c => c.Id == pedidoId);
            return pedido == null ? null : MapsPedido(pedido);
        }

        public async Task<bool> PuedeVerPedidoAsync(int pedidoId, string usuarioId, string? correo)
        {
            var pedido = await _db.Compras
                .AsNoTracking()
                .Include(c => c.Cotizacion).ThenInclude(c => c!.SolicitudCotizacion)
                .FirstOrDefaultAsync(c => c.Id == pedidoId);

            if (pedido == null) return false;
            if (pedido.ClienteId == usuarioId) return true;

            return correo != null && pedido.Cotizacion?.SolicitudCotizacion?.Correo != null &&
                   string.Equals(pedido.Cotizacion.SolicitudCotizacion.Correo, correo,
                       StringComparison.OrdinalIgnoreCase);
        }

        public async Task<(bool HayConfig, int Generadas)> DetectarAlertasAsync()
        {
            var plazos = await _db.ConfigPlazosEstado
                .AsNoTracking()
                .Where(p => p.Activo)
                .ToListAsync();

            if (plazos.Count == 0) return (false, 0);

            var proyectos = await _db.SolicitudesCotizacion
                .AsNoTracking()
                .Select(s => new { s.Id, s.Estado, s.FechaSolicitud })
                .ToListAsync();

            var ultimosCambios = await _db.HistorialEstadosProyecto
                .AsNoTracking()
                .GroupBy(h => h.SolicitudCotizacionId)
                .Select(g => new { Id = g.Key, Fecha = g.Max(h => h.FechaCambio) })
                .ToListAsync();

            var inicios = ultimosCambios.ToDictionary(x => x.Id, x => x.Fecha);

            var existentes = (await _db.AlertasRetraso
                    .AsNoTracking()
                    .Select(a => new { a.SolicitudCotizacionId, a.Estado, a.FechaInicioEstado })
                    .ToListAsync())
                .ToHashSet();

            var ahora = DateTime.Now;
            var generadas = 0;

            foreach (var proyecto in proyectos)
            {
                var plazo = plazos.FirstOrDefault(p => p.Estado == proyecto.Estado);
                if (plazo == null) continue;

                var inicio = inicios.TryGetValue(proyecto.Id, out var fechaHistorial)
                    ? fechaHistorial
                    : proyecto.FechaSolicitud;

                var horas = (int)Math.Max(0, (ahora - inicio).TotalHours);
                if (horas <= plazo.HorasMaximas) continue;

                var clave = new { SolicitudCotizacionId = proyecto.Id, proyecto.Estado, FechaInicioEstado = inicio };
                if (existentes.Contains(clave)) continue;

                _db.AlertasRetraso.Add(new AlertaRetraso
                {
                    SolicitudCotizacionId = proyecto.Id,
                    Estado = proyecto.Estado,
                    FechaInicioEstado = inicio,
                    HorasMaximas = plazo.HorasMaximas,
                    HorasTranscurridas = horas,
                    FechaDeteccion = ahora,
                    EstadoAlerta = "Activa"
                });

                existentes.Add(clave);
                generadas++;
            }

            if (generadas > 0) await _db.SaveChangesAsync();

            return (true, generadas);
        }

        public async Task<IReadOnlyList<AlertaRetraso>> ObtenerAlertasAsync(bool soloActivas = true)
        {
            var consulta = _db.AlertasRetraso
                .AsNoTracking()
                .Include(a => a.SolicitudCotizacion)
                .AsQueryable();

            if (soloActivas) consulta = consulta.Where(a => a.EstadoAlerta == "Activa");

            return await consulta
                .OrderByDescending(a => a.FechaDeteccion)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<ConfigPlazoEstado>> ObtenerPlazosAsync()
        {
            return await _db.ConfigPlazosEstado
                .AsNoTracking()
                .OrderBy(p => p.Estado)
                .ToListAsync();
        }

        public async Task<(bool Exito, string? Error)> GuardarPlazoAsync(
            ConfigPlazoEstado plazo, string? usuario = null)
        {
            if (string.IsNullOrWhiteSpace(plazo.Estado))
                return (false, "Debe indicar el estado.");

            if (plazo.HorasMaximas < 1 || plazo.HorasMaximas > 8760)
                return (false, "Las horas máximas deben estar entre 1 y 8760.");

            plazo.Estado = plazo.Estado.Trim();

            var existente = await _db.ConfigPlazosEstado
                .FirstOrDefaultAsync(p => p.Id == plazo.Id || p.Estado == plazo.Estado);

            if (existente == null)
            {
                plazo.FechaActualizacion = DateTime.Now;
                plazo.ActualizadoPor = usuario ?? "Administrador";
                _db.ConfigPlazosEstado.Add(plazo);
            }
            else
            {
                existente.HorasMaximas = plazo.HorasMaximas;
                existente.Activo = plazo.Activo;
                existente.Descripcion = plazo.Descripcion;
                existente.FechaActualizacion = DateTime.Now;
                existente.ActualizadoPor = usuario ?? "Administrador";
            }

            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Exito, string? Error)> AlternarPlazoAsync(int id)
        {
            var plazo = await _db.ConfigPlazosEstado.FirstOrDefaultAsync(p => p.Id == id);
            if (plazo == null) return (false, "La configuración de plazo no existe.");

            plazo.Activo = !plazo.Activo;
            plazo.FechaActualizacion = DateTime.Now;
            await _db.SaveChangesAsync();

            return (true, null);
        }

        private IQueryable<Compra> ConsultarPedidos()
        {
            return _db.Compras
                .AsNoTracking()
                .Include(c => c.Cotizacion).ThenInclude(c => c!.SolicitudCotizacion)
                .Include(c => c.Factura)
                .Include(c => c.TrabajoInstalacion);
        }

        private static PedidoClienteViewModel MapsPedido(Compra compra)
        {
            var solicitud = compra.Cotizacion?.SolicitudCotizacion;
            var indice = EstadosProyecto.Indice(solicitud?.Estado);
            var trabajo = compra.TrabajoInstalacion;
            var finalizada = compra.Estado == "Finalizada" || solicitud?.Estado == "Finalizado";
            var instalado = indice >= EstadosProyecto.Indice("Instalado") ||
                            trabajo?.Estado == "Instalado" || trabajo?.Estado == "Finalizada";
            var programada = indice >= EstadosProyecto.Indice("Instalación programada") || trabajo != null;
            var produccion = indice >= EstadosProyecto.Indice("En producción");
            var pagada = compra.FechaPago.HasValue || compra.Estado is "Pagada" or "Finalizada" or "En producción";

            return new PedidoClienteViewModel
            {
                Id = compra.Id,
                NumeroOrden = compra.NumeroOrden,
                FechaCompra = compra.FechaCompra,
                Total = compra.Total,
                Estado = compra.Estado,
                EstadoProyecto = solicitud?.Estado,
                Etapas = new[]
                {
                    new EtapaPedidoViewModel
                        { Nombre = "Pedido registrado", Completada = true, Fecha = compra.FechaCompra },
                    new EtapaPedidoViewModel
                        { Nombre = "Pago confirmado", Completada = pagada, Fecha = compra.FechaPago },
                    new EtapaPedidoViewModel
                        { Nombre = "Factura emitida", Completada = compra.Factura != null,
                          Fecha = compra.Factura?.FechaEmision },
                    new EtapaPedidoViewModel
                        { Nombre = "En producción", Completada = produccion },
                    new EtapaPedidoViewModel
                        { Nombre = "Instalación programada", Completada = programada },
                    new EtapaPedidoViewModel
                        { Nombre = "Instalado", Completada = instalado,
                          Fecha = trabajo?.FechaFinalizacion },
                    new EtapaPedidoViewModel
                        { Nombre = "Finalizado", Completada = finalizada }
                }
            };
        }
    }
}
