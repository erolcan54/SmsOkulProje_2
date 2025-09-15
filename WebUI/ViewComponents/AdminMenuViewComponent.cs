using Microsoft.AspNetCore.Mvc;
using WebUI.TokenServices;

namespace WebUI.ViewComponents
{
    public class AdminMenuViewComponent : ViewComponent
    {
        private ITokenServices _tokenServices;

        public AdminMenuViewComponent(ITokenServices tokenServices)
        {
            _tokenServices = tokenServices;
        }

        public async Task<IViewComponentResult> InvokeAsync() 
        {
            ViewData["UserNameSurname"] = _tokenServices.GetUserName.ToString();
            return View();
        }
    }
}
