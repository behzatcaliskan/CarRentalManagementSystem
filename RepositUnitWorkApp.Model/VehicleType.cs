using System.ComponentModel.DataAnnotations;

namespace RepositUnitWorkApp.Model
{
    public class VehicleType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TypeName { get; set; } = string.Empty;

        public string Explanation { get; set; } = string.Empty;

        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}