using Core.Utilities.Results;
using Entity.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace WebUserInterface.Controllers
{
    public class UserController : Controller
    {
        private HttpClient _httpClient;

        public UserController(HttpClient httpClient, IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }

        [Authorize(Roles = "Admin, Institutional Authority, Guidance Counselor, Teacher, Parent")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminList()
        {
            var result = await _httpClient.GetFromJsonAsync<List<Administrator>>("Administrator/GetList");
            return View(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminSil(int id)
        {
            var adminSil = await _httpClient.PostAsJsonAsync("Administrator/Delete",id);
            if (adminSil.IsSuccessStatusCode)
                return Json(new SuccessResult("Admin bilgileri silindi."));
            else
                return Json(new ErrorResult("Silme işlemi sırasında bir hata oluştu."));
        }
    }
}
