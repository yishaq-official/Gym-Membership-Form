using GymMembership.API.DTOs.Members;

namespace GymMembership.API.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalMembersCount { get; set; }
        public int ActiveMembersCount { get; set; }
        public int ExpiredMembersCount { get; set; }
        public int ExpiringSoonCount { get; set; }
        public decimal TotalMonthlyRevenue { get; set; }

        public int TodayVisits { get; set; }
        public string PeakHours { get; set; } = string.Empty;
        public int CapacityPercentage { get; set; }
        public int CurrentVisitors { get; set; }
        public int MaxCapacity { get; set; }

        public List<MemberDto> RecentMembers { get; set; } = new();
    }
}
