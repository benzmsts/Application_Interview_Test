using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Services.Models
{
    public class Manufacturer
    {
        [Key]
        public string Id { get; set; }
        public string ManufacturerName { get; set; }
        public ICollection<VehicleModel> VehicleModels { get; set; }
    }
}