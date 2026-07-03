using Microsoft.AspNetCore.Mvc.Rendering;

namespace RepositUnitWorkApp.Model.ViewModels
{
    public class VehicleViewModel
    {
        public Vehicle Vehicle { get; set; } = new();
        public IEnumerable<SelectListItem> VehicleTypeList { get; set; } = new List<SelectListItem>();
    }
}
