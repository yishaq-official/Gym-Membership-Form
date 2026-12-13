using System.Collections.Generic;

namespace GymMembership.Models
{
    public class DashboardSummary
    {
        public int TotalMembersCount { get; set; }
        public int ActiveMembersCount { get; set; }
        public int ExpiredMembersCount { get; set; }
        public decimal TotalMonthlyRevenue { get; set; }
        public List<MemberModel> RecentMembers { get; set; } = new();
    }
}
