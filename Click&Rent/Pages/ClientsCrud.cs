using Click_Rent.Data;
using Click_Rent.Models;
using System.Collections.Generic;
using System.Linq;

namespace Click_Rent.Pages
{
    public class ClientsCrud
    {
        private readonly RentDbContext _context;

        public ClientsCrud(RentDbContext context)
        {
            _context = context;
        }

        // CREATE
        public void AddClient(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        // READ (all)
        public List<Client> GetAllClients()
        {
            return _context.Clients.ToList();
        }

        // READ (by id)
        public Client GetClientById(int id)
        {
            return _context.Clients.FirstOrDefault(c => c.client_id == id);
        }

        // UPDATE
        public void UpdateClient(Client client)
        {
            _context.Clients.Update(client);
            _context.SaveChanges();
        }

        // DELETE
        public void DeleteClient(int id)
        {
            var client = _context.Clients.FirstOrDefault(c => c.client_id == id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
            }
        }
    }
}
