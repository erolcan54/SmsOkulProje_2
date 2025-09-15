using Microsoft.AspNetCore.Mvc;
using WebUserInterface.Services.JwtTokenServices;

namespace WebUserInterface.ViewComponents
{
    public class InstitutionIndexPageVC : ViewComponent
    {
        private IJwtTokenService _jwtTokenService;
        private HttpClient _httpClient;
        public InstitutionIndexPageVC(IJwtTokenService jwtTokenService, IHttpClientFactory clientFactory)
        {
            _jwtTokenService = jwtTokenService;
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
