using System.ComponentModel.DataAnnotations;

namespace Click_Rent.Models
{
    public class Measurement
    {
        [Key]
        public int MeasurementId { get; set; }

        public int WearId { get; set; }

        public double Temperature { get; set; }

        public double Humidity { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
