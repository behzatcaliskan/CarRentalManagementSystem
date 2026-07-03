using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public MessageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var messages = _unitOfWork.Message
                .GetAll(includeProperties: "AppUser")
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(messages);
        }

        public IActionResult Details(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var message = _unitOfWork.Message.GetFirstOrDefault(
                x => x.Id == id,
                includeProperties: "AppUser"
            );

            if (message == null)
            {
                return NotFound();
            }

            if (!message.IsRead)
            {
                message.IsRead = true;
                _unitOfWork.Message.Update(message);
                _unitOfWork.Save();
            }

            return View(message);
        }

        public IActionResult MarkAsRead(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var message = _unitOfWork.Message.GetFirstOrDefault(x => x.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            message.IsRead = true;
            _unitOfWork.Message.Update(message);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var message = _unitOfWork.Message.GetFirstOrDefault(x => x.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            _unitOfWork.Message.Remove(message);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }
    }
}