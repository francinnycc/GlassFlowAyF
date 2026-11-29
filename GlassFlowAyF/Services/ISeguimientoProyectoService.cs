using GlassFlowAyF.Models;
using GlassFlowAyF.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Services
{
    public interface ISeguimientoProyectoService
    {
        Task<DetalleProyectoViewModel?> ObtenerProyectoAsync(int id);
        Task<IReadOnlyList<HistorialEstadoProyecto>> ObtenerHistorialAsync(int id);
        Task<(bool Exito, string? Error)> CambiarEstadoAsync(int id, string? estado, string? usuario = null);

        Task<IReadOnlyList<PedidoClienteViewModel>> ObtenerPedidosClienteAsync(
            string usuarioId, string? correo);
        Task<PedidoClienteViewModel?> ObtenerPedidoAsync(int pedidoId);
        Task<bool> PuedeVerPedidoAsync(int pedidoId, string usuarioId, string? correo);

        Task<(bool HayConfig, int Generadas)> DetectarAlertasAsync();
        Task<IReadOnlyList<AlertaRetraso>> ObtenerAlertasAsync(bool soloActivas = true);

        Task<IReadOnlyList<ConfigPlazoEstado>> ObtenerPlazosAsync();
        Task<(bool Exito, string? Error)> GuardarPlazoAsync(ConfigPlazoEstado plazo, string? usuario = null);
        Task<(bool Exito, string? Error)> AlternarPlazoAsync(int id);
    }
}
