using System;

namespace GymMembership.Models
{
    public class CreateMemberRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = "Male";
        public string Address { get; set; } = string.Empty;
        public string Category { get; set; } = "Aerobics";
        public DateTime? RegistrationDate { get; set; }
    }
}
