using System;
using System.ComponentModel.DataAnnotations;

namespace GymMembership.Data.Entities
{
    /// <summary>
    /// Stores live DBU Gym facility metrics (today's visits and gym capacity) in SQL Server.
    /// </summary>
    public class FacilityStatus : IAuditable
    {
        [Key]
        public int Id { get; set; }

        public int TodayVisits { get; set; }

        [Required]
        [MaxLength(50)]
        public string PeakHours { get; set; } = "5:00 PM - 8:00 PM";

        public int MaxCapacity { get; set; } = 100;

        public int CurrentVisitors { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
