using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class Client
    {
        [Key]
        public int client_id { get; set; }
        public string name_surname { get; set; }
        public string telephone { get; set; }
        public string client_gender { get; set; }
        public string email { get; set; }
        public string password { get; set; }
    }
}
