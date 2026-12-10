using System.ComponentModel.DataAnnotations;

namespace GymMembership.API.DTOs.Members
{
    public class RenewMemberDto
    {
        [Range(1, 36, ErrorMessage = "Months must be between 1 and 36.")]
        public int Months { get; set; } = 1;
    }
}
