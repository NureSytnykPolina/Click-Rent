using Microsoft.AspNetCore.Mvc;
using Click_Rent.Models;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/measurements")]
    public class MeasurementsController : ControllerBase
    {
        [HttpPost]
        public IActionResult Create([FromBody] Measurement measurement)
        {
            measurement.CreatedAt = DateTime.Now;

            Console.WriteLine(
                $"WearId={measurement.WearId}, " +
                $"Temp={measurement.Temperature}, " +
                $"Humidity={measurement.Humidity}, " +
                $"Time={measurement.CreatedAt}"
            );

            return Ok("Measurement received");
        }
    }
}
