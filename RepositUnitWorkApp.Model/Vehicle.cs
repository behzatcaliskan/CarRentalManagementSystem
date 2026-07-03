using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepositUnitWorkApp.Model
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string VehicleName { get; set; } = string.Empty;

        [Required]
        public string Gear { get; set; } = string.Empty;

        [Required]
        public string EnginePower { get; set; } = string.Empty;

        [Required]
        public string Barcode { get; set; } = string.Empty;

        public double Price { get; set; }

        public string Photo { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        [ForeignKey("VehicleType")]
        public int VehicleTypeId { get; set; }

        public VehicleType? VehicleType { get; set; }

        public ICollection<Rental>? Rentals { get; set; }
    }
}