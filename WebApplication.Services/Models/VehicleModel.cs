using System.ComponentModel.DataAnnotations;

namespace WebApplication.Services.Models
{
    public class VehicleModel
    {
        [Key]
        public string Id { get; set; }

        public string ModelName { get; set; }

        public string ManufacturerId { get; set; }
        public Manufacturer Manufacturer { get; set; }
    }
}