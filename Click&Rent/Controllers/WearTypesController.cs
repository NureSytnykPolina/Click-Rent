using Click_Rent.Data;
using Click_Rent.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WearTypesController : ControllerBase
    {
        private readonly RentDbContext _context;

        public WearTypesController(RentDbContext context)
        {
            _context = context;
        }

        // READ ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Types.ToListAsync());

        // READ BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var type = await _context.Types.FindAsync(id);
            return type == null ? NotFound() : Ok(type);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(WearType type)
        {
            _context.Types.Add(type);
            await _context.SaveChangesAsync();
            return Ok(type);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WearType type)
        {
            if (id != type.type_id) return BadRequest();

            _context.Entry(type).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var type = await _context.Types.FindAsync(id);
            if (type == null) return NotFound();

            _context.Types.Remove(type);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
