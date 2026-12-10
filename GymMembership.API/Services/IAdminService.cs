using GymMembership.API.DTOs.Admins;
using GymMembership.API.DTOs.Auth;

namespace GymMembership.API.Services
{
    public interface IAdminService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task<AdminProfileDto?> GetProfileAsync(int adminId);
        Task<(bool Success, string? Error, AdminProfileDto? Profile)> UpdateProfileAsync(int adminId, UpdateAdminProfileDto request);
        Task<(bool Success, string? Error)> ChangePasswordAsync(int adminId, ChangePasswordDto request);
    }
}
