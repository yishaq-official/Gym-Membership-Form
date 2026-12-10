using System.ComponentModel.DataAnnotations;

namespace GymMembership.API.DTOs.Members
{
    public class CreateMemberDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string Gender { get; set; } = "Male";

        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = "Aerobics";

        public DateTime? RegistrationDate { get; set; }
    }
}
