using Click_Rent.Data;
using Click_Rent.Models;
using Microsoft.EntityFrameworkCore;

namespace Click_Rent.Services
{
    public class RentService
    {
        private readonly RentDbContext _db;

        public RentService(RentDbContext db)
        {
            _db = db;
        }

        public async Task<Rent> CreateRentAsync(int clientId, int wearId, DateTime startDate, DateTime endDate)
        {
            // 1) Валідація дат
            if (startDate >= endDate)
                throw new ArgumentException("Start_date must be before end_date");

            // 2) Перевірка існування клієнта
            bool clientExists = await _db.Clients.AnyAsync(c => c.client_id == clientId);
            if (!clientExists)
                throw new Exception("Client not found");

            // 3) Перевірка існування одягу
            var wear = await _db.Wears.FirstOrDefaultAsync(w => w.wear_id == wearId);
            if (wear == null)
                throw new Exception("Wear not found");

            // 4) Перевірка доступності (перетин дат)
            bool isBusy = await _db.Rents.AnyAsync(r =>
                r.wear_id == wearId &&
                r.start_date < endDate &&
                startDate < r.end_date);

            if (isBusy)
                throw new Exception("Wear is already rented for this period");

            // 5) Розрахунок вартості
            int days = (endDate - startDate).Days;
            if (days <= 0)
                throw new Exception("Invalid rent duration");

            int totalPrice = days * wear.price;

            // 6) Створення оренди
            var rent = new Rent
            {
                client_id = clientId,
                wear_id = wearId,
                start_date = startDate,
                end_date = endDate,
                rent_price = totalPrice,
                rent_pay = totalPrice
            };

            _db.Rents.Add(rent);
            await _db.SaveChangesAsync();

            return rent;
        }
    }
}
