using GlassFlowAyF.ViewModels;

namespace GlassFlowAyF.Services
{
    public interface IDashboardAdminService
    {
        Task<DashboardAdminViewModel> ObtenerAsync();
    }
}
