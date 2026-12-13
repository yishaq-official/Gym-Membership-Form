using System.ComponentModel.DataAnnotations;

namespace GymMembership.API.DTOs.Dashboard
{
    public class UpdateFacilityStatusDto
    {
        [Range(0, 10000)]
        public int TodayVisits { get; set; }

        [Required]
        [MaxLength(50)]
        public string PeakHours { get; set; } = "5:00 PM - 8:00 PM";

        [Range(1, 5000)]
        public int MaxCapacity { get; set; } = 100;

        [Range(0, 5000)]
        public int CurrentVisitors { get; set; }
    }
}
