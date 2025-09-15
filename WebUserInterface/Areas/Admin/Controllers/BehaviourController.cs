using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.BehaviourDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;

namespace WebUserInterface.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class BehaviourController : Controller
    {
        private HttpClient _httpClient;
        public BehaviourController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }
        public async Task<IActionResult> Index()
        {
            var resultBehaviourType = await _httpClient.GetFromJsonAsync<List<BehaviourType>>("BehaviourType/GetList");
            ViewData["PositiveBehaviourCount"] = await _httpClient.GetFromJsonAsync<int>("Behaviour/PositiveBehaviourCount");
            ViewData["NegativeBehaviourCount"] = await _httpClient.GetFromJsonAsync<int>("Behaviour/NegativeBehaviourCount");
            var presult= await _httpClient.GetFromJsonAsync<List<Behaviour>>("Behaviour/GetListByBehaviourTypeId/"+1);
            var nresult = await _httpClient.GetFromJsonAsync<List<Behaviour>>("Behaviour/GetListByBehaviourTypeId/" + 2);
            ViewData["PositiveBehaviourList"] = presult;
            ViewData["NegativeBehaviourList"] = nresult;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourDelete(int id)
        {
            var result = await _httpClient.PostAsJsonAsync("Behaviour/Delete/", id);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
                return Json(new SuccessResult(data));
            return Json(new ErrorResult(data));
        }

        public async Task<IActionResult> BehaviourAdd(int id)
        {
            ViewData["behaviourId"] = id;
            CreateBehaviourDto behaviour = new CreateBehaviourDto();
            return View(behaviour);
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourAdd(CreateBehaviourDto model)
        {
            Behaviour entity = new Behaviour();
            entity.BehaviourName=model.BehaviourName;
            entity.BehaviourTypeId=model.BehaviourTypeId;
            var result = await _httpClient.PostAsJsonAsync("Behaviour/Add", entity);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                ViewData["behaviourId"] = model.BehaviourTypeId;
                return RedirectToAction("Index", "Behaviour", new { area="Admin"});
            }
            ViewData["AddErrorMessage"] = data;
            return View(entity);
        }

        public async Task<IActionResult> BehaviourUpdate(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<Behaviour>("Behaviour/GetById/"+id);
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> BehaviourUpdate(Behaviour model)
        {
            var result = await _httpClient.PostAsJsonAsync("Behaviour/Update", model);
            var data = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Behaviour", new { area = "Admin" });
            }
            ViewData["UpdateErrorMessage"] = data;
            return View(model);
        }
    }
}
