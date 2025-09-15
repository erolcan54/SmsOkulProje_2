using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    [AllowAnonymous]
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
