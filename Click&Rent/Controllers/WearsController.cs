using Click_Rent.Data;
using Click_Rent.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WearsController : ControllerBase
    {
        private readonly RentDbContext _context;

        public WearsController(RentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Wears.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var wear = await _context.Wears.FindAsync(id);
            return wear == null ? NotFound() : Ok(wear);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Wear wear)
        {
            _context.Wears.Add(wear);
            await _context.SaveChangesAsync();
            return Ok(wear);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Wear wear)
        {
            if (id != wear.wear_id) return BadRequest();

            _context.Entry(wear).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var wear = await _context.Wears.FindAsync(id);
            if (wear == null) return NotFound();

            _context.Wears.Remove(wear);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
