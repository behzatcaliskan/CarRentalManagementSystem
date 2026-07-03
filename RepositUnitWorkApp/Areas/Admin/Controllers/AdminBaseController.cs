using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                context.Result = RedirectToAction("Login", "Account", new { area = "" });
                return;
            }

            base.OnActionExecuting(context);
        }

        protected void AddLog(IUnitOfWork unitOfWork, string process, string description)
        {
            ActivityLog log = new ActivityLog
            {
                UserFullName = HttpContext.Session.GetString("FullName") ?? "Bilinmeyen Kullanıcı",
                UserEmail = HttpContext.Session.GetString("Email") ?? "Bilinmeyen Email",
                Role = HttpContext.Session.GetString("Role") ?? "Bilinmeyen Rol",
                Process = process,
                Description = description,
                ControllerName = RouteData.Values["controller"]?.ToString() ?? "",
                ActionName = RouteData.Values["action"]?.ToString() ?? "",
                CreatedDate = DateTime.Now
            };

            unitOfWork.ActivityLog.Add(log);
            unitOfWork.Save();
        }
    }
}