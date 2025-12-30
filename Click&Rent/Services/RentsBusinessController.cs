using Click_Rent.Services;
using Microsoft.AspNetCore.Mvc;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/rents-business")]
    public class RentsBusinessController : ControllerBase
    {
        private readonly RentService _service;

        public RentsBusinessController(RentService service)
        {
            _service = service;
        }

        [HttpPost("create-with-check")]
        public async Task<IActionResult> CreateWithCheck(
            int clientId,
            int wearId,
            DateTime startDate,
            DateTime endDate)
        {
            try
            {
                var rent = await _service.CreateRentAsync(clientId, wearId, startDate, endDate);
                return Ok(rent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
