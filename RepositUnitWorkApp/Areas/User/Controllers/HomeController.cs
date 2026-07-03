using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;

namespace RepositUnitWorkApp.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "User")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var vehicles = _unitOfWork.Vehicle
                .GetAll(includeProperties: "VehicleType")
                .OrderBy(x => x.VehicleName)
                .ToList();

            return View(vehicles);
        }
    }
}