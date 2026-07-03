using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;
using RepositUnitWorkApp.Model.ViewModels;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hostEnvironment,
            ILogger<VehicleController> logger)
        {
            _unitOfWork = unitOfWork;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var vehicleList = _unitOfWork.Vehicle.GetAll(includeProperties: "VehicleType");

            _logger.LogInformation(
                "Toplam {Count} adet araç veritabanýndan listelendi.",
                vehicleList.Count()
            );

            return View(vehicleList);
        }

        [HttpGet]
        public IActionResult Upsert(int? id = 0)
        {
            VehicleViewModel vehicleViewModel = new()
            {
                Vehicle = new Vehicle(),
                VehicleTypeList = _unitOfWork.VehicleType.GetAll().Select(x => new SelectListItem
                {
                    Text = x.TypeName,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id <= 0)
            {
                return View(vehicleViewModel);
            }

            var vehicle = _unitOfWork.Vehicle.GetFirstOrDefault(x => x.Id == id);

            if (vehicle == null)
            {
                _logger.LogWarning(
                    "Güncellenmek istenen araç bulunamadý. Araç Id: {VehicleId}",
                    id
                );

                return NotFound();
            }

            vehicleViewModel.Vehicle = vehicle;

            _logger.LogInformation(
                "{VehicleName} adlý araç güncelleme ekraný açýldý.",
                vehicle.VehicleName
            );

            return View(vehicleViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(VehicleViewModel vehicleViewModel, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                vehicleViewModel.VehicleTypeList = _unitOfWork.VehicleType.GetAll().Select(x => new SelectListItem
                {
                    Text = x.TypeName,
                    Value = x.Id.ToString()
                });

                _logger.LogWarning(
                    "Araç ekleme/güncelleme iþleminde model doðrulama hatasý oluþtu."
                );

                return View(vehicleViewModel);
            }

            string wwwRootPath = _hostEnvironment.WebRootPath;

            if (file != null && file.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString();
                string uploadRoot = Path.Combine(wwwRootPath, "img", "vehicles");
                string extension = Path.GetExtension(file.FileName);

                if (!Directory.Exists(uploadRoot))
                {
                    Directory.CreateDirectory(uploadRoot);

                    _logger.LogInformation(
                        "Araç görselleri için klasör oluþturuldu: {UploadRoot}",
                        uploadRoot
                    );
                }

                if (!string.IsNullOrWhiteSpace(vehicleViewModel.Vehicle.Photo))
                {
                    string oldRelativePath = vehicleViewModel.Vehicle.Photo.TrimStart('\\', '/');
                    string oldPicPath = Path.Combine(wwwRootPath, oldRelativePath);

                    if (System.IO.File.Exists(oldPicPath))
                    {
                        System.IO.File.Delete(oldPicPath);

                        _logger.LogInformation(
                            "Eski araç görseli silindi: {OldPicPath}",
                            oldPicPath
                        );
                    }
                }

                string newFilePath = Path.Combine(uploadRoot, fileName + extension);

                using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                vehicleViewModel.Vehicle.Photo = "/img/vehicles/" + fileName + extension;

                _logger.LogInformation(
                    "{VehicleName} adlý araç için yeni görsel yüklendi: {PhotoPath}",
                    vehicleViewModel.Vehicle.VehicleName,
                    vehicleViewModel.Vehicle.Photo
                );
            }

            if (vehicleViewModel.Vehicle.Id <= 0)
            {
                _unitOfWork.Vehicle.Add(vehicleViewModel.Vehicle);
                _unitOfWork.Save();

                _logger.LogInformation(
                    "{VehicleName} adlý araç sisteme eklendi. Barkod: {Barcode}, Fiyat: {Price}",
                    vehicleViewModel.Vehicle.VehicleName,
                    vehicleViewModel.Vehicle.Barcode,
                    vehicleViewModel.Vehicle.Price
                );

                AddLog(
                    _unitOfWork,
                    "Araç Eklendi",
                    $"{vehicleViewModel.Vehicle.VehicleName} adlý araç sisteme eklendi."
                );
            }
            else
            {
                _unitOfWork.Vehicle.Update(vehicleViewModel.Vehicle);
                _unitOfWork.Save();

                _logger.LogInformation(
                    "{VehicleName} adlý araç güncellendi. Araç Id: {VehicleId}",
                    vehicleViewModel.Vehicle.VehicleName,
                    vehicleViewModel.Vehicle.Id
                );

                AddLog(
                    _unitOfWork,
                    "Araç Güncellendi",
                    $"{vehicleViewModel.Vehicle.VehicleName} adlý araç güncellendi."
                );
            }

            return RedirectToAction("Index");
        }

      

        public IActionResult Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                _logger.LogWarning(
                    "Silme iþlemi için geçersiz araç Id gönderildi. Id: {VehicleId}",
                    id
                );

                return NotFound();
            }

            var vehicle = _unitOfWork.Vehicle.GetFirstOrDefault(x => x.Id == id);

            if (vehicle == null)
            {
                _logger.LogWarning(
                    "Silinmek istenen araç bulunamadý. Araç Id: {VehicleId}",
                    id
                );

                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(vehicle.Photo))
            {
                string oldRelativePath = vehicle.Photo.TrimStart('\\', '/');
                string oldPicPath = Path.Combine(_hostEnvironment.WebRootPath, oldRelativePath);

                if (System.IO.File.Exists(oldPicPath))
                {
                    System.IO.File.Delete(oldPicPath);

                    _logger.LogInformation(
                        "{VehicleName} adlý aracýn görseli silindi: {OldPicPath}",
                        vehicle.VehicleName,
                        oldPicPath
                    );
                }
            }

            _unitOfWork.Vehicle.Remove(vehicle);
            _unitOfWork.Save();

            _logger.LogWarning(
                "{VehicleName} adlý araç sistemden silindi. Araç Id: {VehicleId}",
                vehicle.VehicleName,
                vehicle.Id
            );

            AddLog(
                _unitOfWork,
                "Araç Silindi",
                $"{vehicle.VehicleName} adlý araç sistemden silindi."
            );

            return RedirectToAction("Index");
        }
    }
}