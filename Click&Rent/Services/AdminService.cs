using Click_Rent.Data;
using Microsoft.EntityFrameworkCore;

namespace Click_Rent.Services
{
    public class AdminService
    {
        private readonly RentDbContext _db;

        public AdminService(RentDbContext db)
        {
            _db = db;
        }

        // 📊 Dashboard: загальна статистика
        public async Task<object> GetSystemStatisticsAsync()
        {
            return new
            {
                total_clients = await _db.Clients.CountAsync(),
                total_wears = await _db.Wears.CountAsync(),
                total_rents = await _db.Rents.CountAsync()
            };
        }

        // ❌ Примусове завершення оренди
        public async Task ForceCloseRentAsync(int rentId)
        {
            var rent = await _db.Rents.FirstOrDefaultAsync(r => r.rent_id == rentId);
            if (rent == null)
                throw new Exception("Rent not found");

            // Адмін може завершити оренду достроково
            rent.end_date = DateTime.Now;
            await _db.SaveChangesAsync();
        }
    }
}
