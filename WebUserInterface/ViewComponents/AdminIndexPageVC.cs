using Entity.Concrete;
using Entity.Dto.InstitutionDtos;
using Microsoft.AspNetCore.Mvc;
using WebUserInterface.Services.JwtTokenServices;

namespace WebUserInterface.ViewComponents
{
    public class AdminIndexPageVC : ViewComponent
    {
        private IJwtTokenService _jwtTokenService;
        private HttpClient _httpClient;
        public AdminIndexPageVC(IJwtTokenService jwtTokenService, IHttpClientFactory clientFactory)
        {
            _jwtTokenService = jwtTokenService;
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["PositiveBehaviourCount"] = await _httpClient.GetFromJsonAsync<int>("Behaviour/PositiveBehaviourCount");
            ViewData["NegativeBehaviourCount"] = await _httpClient.GetFromJsonAsync<int>("Behaviour/NegativeBehaviourCount");
            ViewData["GetInstitutionCount"] = await _httpClient.GetFromJsonAsync<int>("Institution/GetInstitutionCount");
            ViewData["GetUserCount"] = await _httpClient.GetFromJsonAsync<int>("User/GetUserCount");
            ViewData["InstitutionTake5"] = await _httpClient.GetFromJsonAsync<List<DisplayInstitutionDto>>("Institution/GetListTake5");
            return View();
        }
    }
}
