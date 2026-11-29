using System.ComponentModel.DataAnnotations;
using GlassFlowAyF.Models;

namespace GlassFlowAyF.ViewModels
{
    public class DetalleProyectoViewModel
    {
        public SolicitudCotizacion Solicitud { get; set; } = new();

        public IReadOnlyList<HistorialEstadoProyecto> Historial { get; set; } =
            Array.Empty<HistorialEstadoProyecto>();

        public IReadOnlyList<AlertaRetraso> Alertas { get; set; } =
            Array.Empty<AlertaRetraso>();

        public string EstadoActual => Solicitud.Estado;

        public IReadOnlyList<string> Etapas => EstadosProyecto.Secuencia;

        public int IndiceActual
        {
            get
            {
                var indice = EstadosProyecto.Indice(EstadoActual);
                return indice < 0
                    ? Math.Max(0, Array.IndexOf(EstadosProyecto.Secuencia,
                        EstadosProyecto.EstadoParaLineaTiempo(EstadoActual)))
                    : indice;
            }
        }

        public string? EstadoSiguiente =>
            IndiceActual >= 0 && IndiceActual + 1 < EstadosProyecto.Secuencia.Length
                ? EstadosProyecto.Secuencia[IndiceActual + 1]
                : null;
    }

    public class CambioEstadoProyectoViewModel
    {
        public int SolicitudCotizacionId { get; set; }

        [Required(ErrorMessage = EstadosProyecto.MensajeEstadoObligatorio)]
        public string? Estado { get; set; }
    }

    public class EtapaPedidoViewModel
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Completada { get; set; }
        public DateTime? Fecha { get; set; }
    }

    public class PedidoClienteViewModel
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = string.Empty;
        public DateTime FechaCompra { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? EstadoProyecto { get; set; }
        public IReadOnlyList<EtapaPedidoViewModel> Etapas { get; set; } =
            Array.Empty<EtapaPedidoViewModel>();

        public int Progreso
        {
            get
            {
                if (Etapas.Count == 0) return 0;
                return (int)Math.Round(Etapas.Count(e => e.Completada) * 100.0 / Etapas.Count);
            }
        }
    }
}
