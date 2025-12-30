using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class Admin
    {
        [Key]
        public int admin_id { get; set; }
        public string admin_name { get; set; }
        public string login { get; set; }
        public string admin_password { get; set; }
        public string admin_telephone { get; set; }
    }
}
