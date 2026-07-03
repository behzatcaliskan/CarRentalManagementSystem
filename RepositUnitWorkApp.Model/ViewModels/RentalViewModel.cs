using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RepositUnitWorkApp.Model.ViewModels
{
    public class RentalViewModel
    {
        public Rental Rental { get; set; } = new Rental();

        public IEnumerable<SelectListItem>? VehicleList { get; set; }

        public IEnumerable<SelectListItem>? UserList { get; set; }

        public IEnumerable<SelectListItem>? StatusList { get; set; }
    }
}