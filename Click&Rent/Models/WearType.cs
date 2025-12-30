using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class WearType
    {
        [Key]
        public int type_id { get; set; }
        public string type_name { get; set; }
        public string gender { get; set; }
    }
}
