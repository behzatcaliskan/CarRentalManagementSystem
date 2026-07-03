using Microsoft.AspNetCore.Mvc;
using RepositUnitWorkApp.Data.Repository.IRepository;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LogController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var logs = _unitOfWork.ActivityLog
                .GetAll()
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(logs);
        }
    }
}