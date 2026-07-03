using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;
using RepositUnitWorkApp.Model.ViewModels;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RentalController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public RentalController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var rentals = _unitOfWork.Rental.GetAll(includeProperties: "Vehicle,AppUser");
            return View(rentals);
        }

        [HttpGet]
        public IActionResult Upsert(int? id = 0)
        {
            RentalViewModel rentalViewModel = new()
            {
                Rental = new Rental
                {
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(1),
                    Status = "Beklemede"
                },

                VehicleList = _unitOfWork.Vehicle.GetAll().Select(x => new SelectListItem
                {
                    Text = x.VehicleName,
                    Value = x.Id.ToString()
                }),

                UserList = _unitOfWork.AppUser.GetAll().Select(x => new SelectListItem
                {
                    Text = x.FullName + " - " + x.Email,
                    Value = x.Id.ToString()
                }),

                StatusList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Beklemede", Value = "Beklemede" },
                    new SelectListItem { Text = "Onaylandı", Value = "Onaylandı" },
                    new SelectListItem { Text = "Tamamlandı", Value = "Tamamlandı" },
                    new SelectListItem { Text = "İptal Edildi", Value = "İptal Edildi" }
                }
            };

            if (id == null || id <= 0)
            {
                return View(rentalViewModel);
            }

            var rental = _unitOfWork.Rental.GetFirstOrDefault(x => x.Id == id);

            if (rental == null)
            {
                return NotFound();
            }

            rentalViewModel.Rental = rental;

            return View(rentalViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(RentalViewModel rentalViewModel)
        {
            var vehicle = _unitOfWork.Vehicle.GetFirstOrDefault(x => x.Id == rentalViewModel.Rental.VehicleId);

            if (vehicle == null)
            {
                ModelState.AddModelError("", "Seçilen araç bulunamadı.");
            }

            if (rentalViewModel.Rental.EndDate < rentalViewModel.Rental.StartDate)
            {
                ModelState.AddModelError("", "Bitiş tarihi başlangıç tarihinden küçük olamaz.");
            }

            if (!ModelState.IsValid)
            {
                rentalViewModel.VehicleList = _unitOfWork.Vehicle.GetAll().Select(x => new SelectListItem
                {
                    Text = x.VehicleName,
                    Value = x.Id.ToString()
                });

                rentalViewModel.UserList = _unitOfWork.AppUser.GetAll().Select(x => new SelectListItem
                {
                    Text = x.FullName + " - " + x.Email,
                    Value = x.Id.ToString()
                });

                rentalViewModel.StatusList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Beklemede", Value = "Beklemede" },
                    new SelectListItem { Text = "Onaylandı", Value = "Onaylandı" },
                    new SelectListItem { Text = "Tamamlandı", Value = "Tamamlandı" },
                    new SelectListItem { Text = "İptal Edildi", Value = "İptal Edildi" }
                };

                return View(rentalViewModel);
            }

            double dayCount = (rentalViewModel.Rental.EndDate.Date - rentalViewModel.Rental.StartDate.Date).TotalDays;

            if (dayCount <= 0)
            {
                dayCount = 1;
            }

            rentalViewModel.Rental.TotalPrice = dayCount * vehicle.Price;

            if (rentalViewModel.Rental.Id <= 0)
            {
                rentalViewModel.Rental.CreatedDate = DateTime.Now;
                _unitOfWork.Rental.Add(rentalViewModel.Rental);
            }
            else
            {
                _unitOfWork.Rental.Update(rentalViewModel.Rental);
            }

            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var rental = _unitOfWork.Rental.GetFirstOrDefault(x => x.Id == id);

            if (rental == null)
            {
                return NotFound();
            }

            _unitOfWork.Rental.Remove(rental);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }
    }
}