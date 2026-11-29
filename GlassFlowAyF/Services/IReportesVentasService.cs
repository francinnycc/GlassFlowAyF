using GlassFlowAyF.ViewModels;

namespace GlassFlowAyF.Services
{
    public interface IReportesVentasService
    {
        Task<ReportesVentasViewModel> ObtenerResumenAsync();
    }
}
