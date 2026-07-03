using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Areas.User.Controllers
{
    [Area("User")]
    public class MessageController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MessageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Message message)
        {
            if (HttpContext.Session.GetString("Role") != "User")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            message.AppUserId = userId;
            message.CreatedDate = DateTime.Now;
            message.IsRead = false;

            _unitOfWork.Message.Add(message);
            _unitOfWork.Save();

            TempData["Success"] = "Mesajınız başarıyla iletildi. En kısa sürede sizinle iletişime geçilecektir.";

            return RedirectToAction("Index", "Home", new { area = "User" });
        }
    }
}