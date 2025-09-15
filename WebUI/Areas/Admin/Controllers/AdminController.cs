using Core.Utilities.Results;
using Core.Utilities.Security.JWT;
using Entity.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using WebUI.TokenServices;

namespace WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private HttpClient _httpClient;

        public AdminController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AdminList()
        {
            var result = await _httpClient.GetFromJsonAsync<List<Administrator>>("Administrator/GetList");
            
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> AdminDelete(int id)
        {
            return null;
        }
    }
}
