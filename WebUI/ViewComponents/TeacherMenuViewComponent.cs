using Microsoft.AspNetCore.Mvc;
using WebUI.TokenServices;

namespace WebUI.ViewComponents
{
    public class TeacherMenuViewComponent : ViewComponent
    {
        private ITokenServices _tokenServices;

        public TeacherMenuViewComponent(ITokenServices tokenServices)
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
