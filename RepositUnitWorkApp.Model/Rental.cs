using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RepositUnitWorkApp.Model
{
    public class Rental
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public double TotalPrice { get; set; }

        public string Status { get; set; } = "Beklemede";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("Vehicle")]
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

        [ForeignKey("AppUser")]
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
