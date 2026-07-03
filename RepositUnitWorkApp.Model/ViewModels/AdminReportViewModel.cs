using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositUnitWorkApp.Model.ViewModels
{
    public class AdminReportViewModel
    {
        public IEnumerable<Rental>? RecentRentals { get; set; }

        public IEnumerable<Vehicle>? AvailableVehicles { get; set; }

        public IEnumerable<VehicleTypeReportItem>? VehicleTypeReports { get; set; }

        public IEnumerable<UserRentalReportItem>? UserRentalReports { get; set; }

        public IEnumerable<VehicleIncomeReportItem>? VehicleIncomeReports { get; set; }
    }

    public class VehicleTypeReportItem
    {
        public string VehicleTypeName { get; set; } = string.Empty;
        public int VehicleCount { get; set; }
    }

    public class UserRentalReportItem
    {
        public string FullName { get; set; } = string.Empty;
        public int RentalCount { get; set; }
        public double TotalPrice { get; set; }
    }

    public class VehicleIncomeReportItem
    {
        public string VehicleName { get; set; } = string.Empty;
        public int RentalCount { get; set; }
        public double TotalIncome { get; set; }
    }
}
