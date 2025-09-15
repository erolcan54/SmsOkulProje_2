using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.Administrator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace WebUserInterface.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private HttpClient _httpClient;
        public HomeController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AdminList() {
            var result = await _httpClient.GetFromJsonAsync<List<Administrator>>("Administrator/GetList");
            return View(result);
        }

        [HttpPost]
        public async Task<JsonResult> AdminSil(int id)
        {
            var result = await _httpClient.PostAsJsonAsync("Administrator/Delete/",id);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
                return Json(new SuccessResult(data));
            return Json(new ErrorResult(data));
        }

        public async Task<IActionResult> AdminGuncelle(int id) 
        {
            var result = await _httpClient.GetFromJsonAsync<Administrator>("Administrator/GetById/"+id);
            DisplayAdministratorDto adminDto= new DisplayAdministratorDto();
            adminDto.Id = id;
            adminDto.UpdatedDate = DateTime.Now;
            adminDto.CreatedDate = result.CreatedDate;
            adminDto.DeletedDate = result.DeletedDate;
            adminDto.Name = result.Name;
            adminDto.SurName = result.SurName;
            adminDto.Phone = result.Phone;
            return View(adminDto);
        }

        [HttpPost]
        public async Task<IActionResult> AdminGuncelle(DisplayAdministratorDto model) {
            
            Administrator administrator=new Administrator();
            administrator.Id = model.Id;
            administrator.Name = model.Name;    
            administrator.SurName = model.SurName;
            administrator.Status = model.Status;
            administrator.CreatedDate = model.CreatedDate;
            administrator.UpdatedDate = model.UpdatedDate;
            administrator.DeletedDate = model.DeletedDate;
            administrator.Phone = model.Phone;
            var result = await _httpClient.PostAsJsonAsync("Administrator/Update", administrator);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode) {
                ViewData["UpdateSuccessMessage"]=data;
                return View(model);
            }
            ViewData["UpdateErrorMessage"] = data; 
            return View(model);
        }

        public IActionResult AdminEkle()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminEkle(Administrator model)
        {
            var result = await _httpClient.PostAsJsonAsync("Administrator/Add", model);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                ViewData["AddSuccessMessage"] = data;
                return View(model);
            }
            ViewData["AddErrorMessage"] = data;
            return View(model);
        }


    }
}
