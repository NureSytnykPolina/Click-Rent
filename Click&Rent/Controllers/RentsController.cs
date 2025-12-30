using Click_Rent.Data;
using Click_Rent.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentsController : ControllerBase
    {
        private readonly RentDbContext _context;

        public RentsController(RentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Rents.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var rent = await _context.Rents.FindAsync(id);
            return rent == null ? NotFound() : Ok(rent);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Rent rent)
        {
            _context.Rents.Add(rent);
            await _context.SaveChangesAsync();
            return Ok(rent);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Rent rent)
        {
            if (id != rent.rent_id) return BadRequest();

            _context.Entry(rent).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rent = await _context.Rents.FindAsync(id);
            if (rent == null) return NotFound();

            _context.Rents.Remove(rent);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
