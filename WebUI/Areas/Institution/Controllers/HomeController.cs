using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Areas.Institution.Controllers
{
    [Area("Institution")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Institutional Authority")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
