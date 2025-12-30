using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class Rent
    {
        [Key]
        public int rent_id { get; set; }
        public int wear_id { get; set; }
        public int client_id { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public int rent_price { get; set; }
        public int rent_pay { get; set; }
    }
}
