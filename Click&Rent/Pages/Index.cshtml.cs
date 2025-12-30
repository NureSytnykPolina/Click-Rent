using Microsoft.AspNetCore.Mvc.RazorPages;
using Click_Rent.Data;
using System.Linq;

namespace Click_Rent.Pages
{
    public class IndexModel : PageModel
    {
        private readonly RentDbContext _context;

        public int ClientsCount { get; set; }

        public IndexModel(RentDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            ClientsCount = _context.Clients.Count();
        }
    }
}
