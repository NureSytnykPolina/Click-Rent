using Microsoft.AspNetCore.Mvc;
using Click_Rent.Data;
using Click_Rent.Models;
using System.Collections.Generic;
using System.Linq;

namespace Click_Rent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly RentDbContext _context;

        public ClientsController(RentDbContext context)
        {
            _context = context;
        }

        // GET: api/clients
        [HttpGet]
        public ActionResult<IEnumerable<Client>> GetAll()
        {
            return _context.Clients.ToList();
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public ActionResult<Client> GetById(int id)
        {
            var client = _context.Clients.FirstOrDefault(c => c.client_id == id);
            if (client == null)
                return NotFound();

            return client;
        }

        // POST: api/clients
        [HttpPost]
        public ActionResult<Client> Create(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById),
                new { id = client.client_id }, client);
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Client client)
        {
            if (id != client.client_id)
                return BadRequest();

            _context.Clients.Update(client);
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var client = _context.Clients.FirstOrDefault(c => c.client_id == id);
            if (client == null)
                return NotFound();

            _context.Clients.Remove(client);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
