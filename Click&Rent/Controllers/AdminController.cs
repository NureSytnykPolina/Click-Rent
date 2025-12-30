using Click_Rent.Services;
using Microsoft.AspNetCore.Mvc;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        // 📊 Dashboard
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _adminService.GetSystemStatisticsAsync();
            return Ok(stats);
        }

        // ❌ Примусове завершення оренди
        [HttpPost("force-close-rent/{rentId}")]
        public async Task<IActionResult> ForceCloseRent(int rentId)
        {
            await _adminService.ForceCloseRentAsync(rentId);
            return Ok("Rent closed by admin");
        }
    }
}
