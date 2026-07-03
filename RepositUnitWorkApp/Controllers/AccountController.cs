using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;
using RepositUnitWorkApp.Model.ViewModels;

namespace RepositUnitWorkApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IUnitOfWork unitOfWork, ILogger<AccountController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _unitOfWork.AppUser.GetFirstOrDefault(x =>
                x.Email == model.Email &&
                x.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Email veya şifre hatalı.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Role", user.Role);

            _logger.LogInformation("{Email} sisteme giriş yaptı. Rol: {Role}", user.Email, user.Role);

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home", new { area = "User" });
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = _unitOfWork.AppUser.GetFirstOrDefault(x => x.Email == model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("", "Bu email adresi zaten kayıtlı.");
                return View(model);
            }

            AppUser newUser = new AppUser
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password,
                Role = "User",
                CreatedDate = DateTime.Now
            };

            _unitOfWork.AppUser.Add(newUser);
            _unitOfWork.Save();

            _logger.LogInformation("{Email} adresiyle yeni kullanıcı kaydı oluşturuldu.", newUser.Email);

            TempData["Success"] = "Kayıt başarılı. Şimdi giriş yapabilirsiniz.";

            return RedirectToAction("Login", "Account");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}