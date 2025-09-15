using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Areas.Parent.Controllers
{
    [Area("Parent")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Parent")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
