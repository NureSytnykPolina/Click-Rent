using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class Wear
    {
        [Key]
        public int wear_id { get; set; }
        public int type_id { get; set; }
        public int price { get; set; }
        public string size { get; set; }
        public string height { get; set; }
    }
}
