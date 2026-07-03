using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model.ViewModels;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<HomeController> _logger;

        private const string DashboardCacheKey = "AdminDashboardCache";

        public HomeController(
            IUnitOfWork unitOfWork,
            IMemoryCache memoryCache,
            ILogger<HomeController> logger)
        {
            _unitOfWork = unitOfWork;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (!_memoryCache.TryGetValue(DashboardCacheKey, out AdminDashboardViewModel? model))
            {
                var vehicles = _unitOfWork.Vehicle.GetAll();
                var rentals = _unitOfWork.Rental.GetAll();
                var users = _unitOfWork.AppUser.GetAll();
                var messages = _unitOfWork.Message.GetAll();

                model = new AdminDashboardViewModel
                {
                    VehicleTypeCount = _unitOfWork.VehicleType.GetAll().Count(),
                    VehicleCount = vehicles.Count(),
                    AvailableVehicleCount = vehicles.Count(x => x.IsAvailable),
                    NotAvailableVehicleCount = vehicles.Count(x => !x.IsAvailable),

                    RentalCount = rentals.Count(),
                    PendingRentalCount = rentals.Count(x => x.Status == "Beklemede"),
                    ApprovedRentalCount = rentals.Count(x => x.Status == "Onaylandý"),
                    CompletedRentalCount = rentals.Count(x => x.Status == "Tamamlandý"),
                    CancelledRentalCount = rentals.Count(x => x.Status == "Ýptal Edildi"),

                    UserCount = users.Count(),
                    MessageCount = messages.Count(),
                    UnreadMessageCount = messages.Count(x => x.IsRead == false),

                    TotalRentalIncome = rentals
                        .Where(x => x.Status == "Onaylandý" || x.Status == "Tamamlandý")
                        .Sum(x => x.TotalPrice)
                };

                MemoryCacheEntryOptions cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));

                _memoryCache.Set(DashboardCacheKey, model, cacheOptions);

                _logger.LogInformation("Admin dashboard verileri veritabanýndan çekildi ve cache'e kaydedildi.");

                AddLog(
                    _unitOfWork,
                    "Dashboard Cache Oluþturuldu",
                    "Admin dashboard verileri veritabanýndan çekilerek cache'e alýndý."
                );
            }
            else
            {
                _logger.LogInformation("Admin dashboard verileri cache üzerinden getirildi.");
            }

            return View(model);
        }

        public IActionResult ClearDashboardCache()
        {
            _memoryCache.Remove(DashboardCacheKey);

            _logger.LogWarning("Admin dashboard cache temizlendi.");

            AddLog(
                _unitOfWork,
                "Dashboard Cache Temizlendi",
                "Admin dashboard cache verileri manuel olarak temizlendi."
            );

            return RedirectToAction("Index");
        }

     

        public IActionResult Privacy()
        {
            return View();
        }
    }
}