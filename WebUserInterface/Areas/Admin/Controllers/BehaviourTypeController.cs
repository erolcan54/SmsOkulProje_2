using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.BehaviourDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebUserInterface.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class BehaviourTypeController : Controller
    {
        private HttpClient _httpClient;
        public BehaviourTypeController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }
        public async Task<IActionResult> Index()
        {
            var resultBehaviourType = await _httpClient.GetFromJsonAsync<List<BehaviourType>>("BehaviourType/GetList");
            return View(resultBehaviourType);
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourTypeDelete(int id)
        {
            var result = await _httpClient.PostAsJsonAsync("BehaviourType/Delete/", id);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
                return Json(new SuccessResult(data));
            return Json(new ErrorResult(data));
        }

        public async Task<IActionResult> BehaviourTypeAdd(int id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourTypeAdd(string BehaviourTypeName)
        {
            BehaviourType entity = new BehaviourType();
            entity.BehaviourTypeName = BehaviourTypeName;
            var result = await _httpClient.PostAsJsonAsync("BehaviourType/Add", entity);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "BehaviourType", new { area = "Admin" });
            }
            ViewData["AddErrorMessage"] = data;
            return View(entity);
        }

        public async Task<IActionResult> BehaviourTypeUpdate(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<BehaviourType>("BehaviourType/GetById/" + id);
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourTypeUpdate(BehaviourType model)
        {
            var result = await _httpClient.PostAsJsonAsync("BehaviourType/Update", model);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "BehaviourType", new { area = "Admin" });
            }
            ViewData["UpdateErrorMessage"] = data;
            return View(model);
        }
    }
}
