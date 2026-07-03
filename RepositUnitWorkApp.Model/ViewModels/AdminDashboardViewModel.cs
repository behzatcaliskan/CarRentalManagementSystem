using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace RepositUnitWorkApp.Model.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int VehicleTypeCount { get; set; }
        public int VehicleCount { get; set; }
        public int AvailableVehicleCount { get; set; }
        public int NotAvailableVehicleCount { get; set; }

        public int RentalCount { get; set; }
        public int PendingRentalCount { get; set; }
        public int ApprovedRentalCount { get; set; }
        public int CompletedRentalCount { get; set; }
        public int CancelledRentalCount { get; set; }

        public int UserCount { get; set; }
        public int MessageCount { get; set; }
        public int UnreadMessageCount { get; set; }

        public double TotalRentalIncome { get; set; }
    }
}