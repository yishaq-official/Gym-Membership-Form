using GymMembership.API.DTOs.Admins;
using GymMembership.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymMembership.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminsController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AdminProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AdminProfileDto>> GetProfile(int id)
        {
            var profile = await _adminService.GetProfileAsync(id);
            if (profile == null)
                return NotFound(new { message = "Admin not found." });

            return Ok(profile);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(AdminProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AdminProfileDto>> UpdateProfile(int id, [FromBody] UpdateAdminProfileDto request)
        {
            var (success, error, profile) = await _adminService.UpdateProfileAsync(id, request);
            if (!success)
            {
                if (error == "Admin not found.")
                    return NotFound(new { message = error });

                return BadRequest(new { message = error });
            }

            return Ok(profile);
        }

        [HttpPut("{id:int}/password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto request)
        {
            var (success, error) = await _adminService.ChangePasswordAsync(id, request);
            if (!success)
            {
                if (error == "Admin not found.")
                    return NotFound(new { message = error });

                return BadRequest(new { message = error });
            }

            return NoContent();
        }
    }
}
