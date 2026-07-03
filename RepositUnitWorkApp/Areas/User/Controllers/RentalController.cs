using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Areas.User.Controllers
{
    [Area("User")]
    public class RentalController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public RentalController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Create(int vehicleId)
        {
            if (HttpContext.Session.GetString("Role") != "User")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var vehicle = _unitOfWork.Vehicle.GetFirstOrDefault(
                x => x.Id == vehicleId,
                includeProperties: "VehicleType"
            );

            if (vehicle == null)
            {
                return NotFound();
            }

            if (!vehicle.IsAvailable)
            {
                TempData["Error"] = "Bu araç şu anda kiralamaya uygun değil.";
                return RedirectToAction("Index", "Home", new { area = "User" });
            }

            ViewBag.Vehicle = vehicle;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int vehicleId, DateTime startDate, DateTime endDate)
        {
            if (HttpContext.Session.GetString("Role") != "User")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var vehicle = _unitOfWork.Vehicle.GetFirstOrDefault(x => x.Id == vehicleId);

            if (vehicle == null)
            {
                return NotFound();
            }

            if (endDate < startDate)
            {
                ViewBag.Vehicle = vehicle;
                ModelState.AddModelError("", "Bitiş tarihi başlangıç tarihinden küçük olamaz.");
                return View();
            }

            double dayCount = (endDate.Date - startDate.Date).TotalDays;

            if (dayCount <= 0)
            {
                dayCount = 1;
            }

            Rental rental = new Rental
            {
                VehicleId = vehicle.Id,
                AppUserId = userId.Value,
                StartDate = startDate,
                EndDate = endDate,
                TotalPrice = dayCount * vehicle.Price,
                Status = "Beklemede",
                CreatedDate = DateTime.Now
            };

            _unitOfWork.Rental.Add(rental);
            _unitOfWork.Save();

            TempData["Success"] = "Kiralama talebiniz başarıyla alındı. Araç uygunluğu ve tarih aralığı kontrol edildikten sonra süreç başlatılacaktır.";

            return RedirectToAction("Index", "Home", new { area = "User" });
        }
    }
}