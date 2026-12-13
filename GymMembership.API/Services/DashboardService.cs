using GymMembership.API.DTOs.Dashboard;
using GymMembership.Data.Context;
using GymMembership.Data.Entities;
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
            DateTime soonCutoff = today.AddDays(7);
            var query = _context.Members.AsNoTracking();

            int totalCount = await query.CountAsync();
            int activeCount = await query.CountAsync(m => m.ExpirationDate.Date >= today);
            int expiringSoonCount = await query.CountAsync(m =>
                m.ExpirationDate.Date >= today && m.ExpirationDate.Date <= soonCutoff);

            decimal totalRevenue = await query
                .Where(m => m.ExpirationDate.Date >= today)
                .SumAsync(m => (decimal?)m.MonthlyFee) ?? 0m;

            var recentMembers = await query
                .OrderByDescending(m => m.RegistrationDate)
                .ThenByDescending(m => m.Id)
                .Take(recentCount)
                .ToListAsync();

            var facility = await _context.FacilityStatuses
                .AsNoTracking()
                .OrderBy(f => f.Id)
                .FirstOrDefaultAsync();

            int maxCapacity = facility?.MaxCapacity ?? 100;
            int currentVisitors = facility?.CurrentVisitors ?? 0;
            int capacityPct = maxCapacity > 0
                ? Math.Clamp(currentVisitors * 100 / maxCapacity, 0, 100)
                : 0;

            var facility = await _context.FacilityStatuses
                .AsNoTracking()
                .OrderBy(f => f.Id)
                .FirstOrDefaultAsync();

            int maxCapacity = facility?.MaxCapacity ?? 100;
            int currentVisitors = facility?.CurrentVisitors ?? 0;
            int capacityPct = maxCapacity > 0
                ? Math.Clamp(currentVisitors * 100 / maxCapacity, 0, 100)
                : 0;

            return new DashboardSummaryDto
            {
                TotalMembersCount = totalCount,
                ActiveMembersCount = activeCount,
                ExpiredMembersCount = totalCount - activeCount,
                ExpiringSoonCount = expiringSoonCount,
                TotalMonthlyRevenue = totalRevenue,
                TodayVisits = facility?.TodayVisits ?? 0,
                PeakHours = facility?.PeakHours ?? "5:00 PM - 8:00 PM",
                CapacityPercentage = capacityPct,
                CurrentVisitors = currentVisitors,
                MaxCapacity = maxCapacity,
                TodayVisits = facility?.TodayVisits ?? 0,
                PeakHours = facility?.PeakHours ?? "5:00 PM - 8:00 PM",
                CapacityPercentage = capacityPct,
                CurrentVisitors = currentVisitors,
                MaxCapacity = maxCapacity,
                RecentMembers = recentMembers.Select(MemberService.ToDto).ToList()
            };
        }

        public async Task<DashboardSummaryDto> UpdateFacilityStatusAsync(UpdateFacilityStatusDto request)
        {
            var facility = await _context.FacilityStatuses
                .OrderBy(f => f.Id)
                .FirstOrDefaultAsync();

            if (facility == null)
            {
                facility = new FacilityStatus();
                _context.FacilityStatuses.Add(facility);
            }

            facility.TodayVisits = request.TodayVisits;
            facility.PeakHours = request.PeakHours.Trim();
            facility.MaxCapacity = request.MaxCapacity;
            facility.CurrentVisitors = Math.Min(request.CurrentVisitors, request.MaxCapacity);

            await _context.SaveChangesAsync();

            return await GetSummaryAsync();
        }

        public async Task<DashboardSummaryDto> UpdateFacilityStatusAsync(UpdateFacilityStatusDto request)
        {
            var facility = await _context.FacilityStatuses
                .OrderBy(f => f.Id)
                .FirstOrDefaultAsync();

            if (facility == null)
            {
                facility = new FacilityStatus();
                _context.FacilityStatuses.Add(facility);
            }

            facility.TodayVisits = request.TodayVisits;
            facility.PeakHours = request.PeakHours.Trim();
            facility.MaxCapacity = request.MaxCapacity;
            facility.CurrentVisitors = Math.Min(request.CurrentVisitors, request.MaxCapacity);

            await _context.SaveChangesAsync();

            return await GetSummaryAsync();
        }
    }
}
