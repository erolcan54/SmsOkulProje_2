using Microsoft.AspNetCore.Mvc;

namespace WebUserInterface.Controllers
{
    public class ErrorPageController : Controller
    {
        public IActionResult NotFound404()
        {
            return View();
        }

        public IActionResult InternalServerError500()
        {
            return View();
        }

        public IActionResult AccessDenied403()
        {
            return View();
        }
    }
}
