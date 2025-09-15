using Microsoft.AspNetCore.Mvc;
using WebUserInterface.Services.JwtTokenServices;

namespace WebUserInterface.ViewComponents
{
    public class AdminNavbarVC : ViewComponent
    {
        private IJwtTokenService _jwtTokenService;

        public AdminNavbarVC(IJwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["UserName"] = _jwtTokenService.GetUserName.ToString();
            return View();
        }
    }
}
