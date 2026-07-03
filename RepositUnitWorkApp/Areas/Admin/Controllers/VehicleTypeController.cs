using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleTypeController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public VehicleTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            IEnumerable<VehicleType> vehicleTypes = _unitOfWork.VehicleType.GetAll();
            return View(vehicleTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VehicleType vehicleType)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.VehicleType.Add(vehicleType);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            return View(vehicleType);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var type = _unitOfWork.VehicleType.GetFirstOrDefault(x => x.Id == id);

            if (type == null)
            {
                return NotFound();
            }

            return View(type);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(VehicleType vehicleType)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.VehicleType.Update(vehicleType);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            return View(vehicleType);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var type = _unitOfWork.VehicleType.GetFirstOrDefault(x => x.Id == id);

            if (type == null)
            {
                return NotFound();
            }

            _unitOfWork.VehicleType.Remove(type);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
