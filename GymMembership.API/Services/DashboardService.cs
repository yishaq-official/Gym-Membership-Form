using GymMembership.API.DTOs.Dashboard;
using GymMembership.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(int recentCount = 5)
        {
            DateTime today = DateTime.Today;
            var query = _context.Members.AsNoTracking();

            int totalCount = await query.CountAsync();
            int activeCount = await query.CountAsync(m => m.ExpirationDate.Date >= today);
            decimal totalRevenue = await query
                .Where(m => m.ExpirationDate.Date >= today)
                .SumAsync(m => (decimal?)m.MonthlyFee) ?? 0m;

            var recentMembers = await query
                .OrderByDescending(m => m.RegistrationDate)
                .ThenByDescending(m => m.Id)
                .Take(recentCount)
                .ToListAsync();

            return new DashboardSummaryDto
            {
                TotalMembersCount = totalCount,
                ActiveMembersCount = activeCount,
                ExpiredMembersCount = totalCount - activeCount,
                TotalMonthlyRevenue = totalRevenue,
                RecentMembers = recentMembers.Select(MemberService.ToDto).ToList()
            };
        }
    }
}
