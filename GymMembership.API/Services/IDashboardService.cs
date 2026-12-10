using GymMembership.API.DTOs.Dashboard;

namespace GymMembership.API.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync(int recentCount = 5);
    }
}
