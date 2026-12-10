using GymMembership.API.DTOs.Members;

namespace GymMembership.API.Services
{
    public interface IMemberService
    {
        Task<List<MemberDto>> GetAllAsync(string? search = null, string? status = null, string? category = null);
        Task<MemberDto?> GetByIdAsync(int id);
        Task<MemberDto> CreateAsync(CreateMemberDto request);
        Task<MemberDto?> UpdateAsync(int id, UpdateMemberDto request);
        Task<MemberDto?> RenewAsync(int id, int months = 1);
        Task<bool> DeleteAsync(int id);
    }
}
