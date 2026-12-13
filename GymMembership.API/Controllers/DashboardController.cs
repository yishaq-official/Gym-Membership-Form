using GymMembership.API.DTOs.Dashboard;
using GymMembership.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymMembership.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary([FromQuery] int recentCount = 5)
        {
            int safeCount = Math.Clamp(recentCount, 1, 50);
            var summary = await _dashboardService.GetSummaryAsync(safeCount);
            return Ok(summary);
        }

        [HttpPut("facility")]
        [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DashboardSummaryDto>> UpdateFacilityStatus([FromBody] UpdateFacilityStatusDto request)
        {
            var summary = await _dashboardService.UpdateFacilityStatusAsync(request);
            return Ok(summary);
        }
    }
}
