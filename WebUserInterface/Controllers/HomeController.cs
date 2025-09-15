using Core.Utilities.Security.JWT;
using Entity.Concrete;
using Entity.Dto.UserForLoginPhoneDtos;
using Entity.Dto.UserForLoginSmsPassDtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebUserInterface.Models;

namespace WebUserInterface.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory clientFactory)
        {
            _logger = logger;
            _httpClient = clientFactory.CreateClient("ClientOYS");
        }

        public IActionResult Index() { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PhoneControl(UserForLoginPhoneDto model)
        {

            var result = await _httpClient.PostAsJsonAsync("Authenticate/PhoneControl", model);
            if (!result.IsSuccessStatusCode)
            {
                ViewData["PhoneHataMesaj"] = result.Content.ReadAsStringAsync().Result;
                return View(nameof(Index));
            }
            User res = await result.Content.ReadFromJsonAsync<User>();
            UserForLoginSmsPassDto data = new UserForLoginSmsPassDto()
            {
                UserId = res.Id,
                Name = res.Name,
                Surname = res.SurName,
                Code = ""
            };
            return View("GetPasswordControl", data);
        }

        public IActionResult GetPasswordControl(UserForLoginSmsPassDto model)
        {
            if (model.UserId == null)
                return View(nameof(Index));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> PasswordControl(UserForLoginSmsPassDto model)
        {
            UserLoginSmsPassword data = new UserLoginSmsPassword()
            {
                UserId = model.UserId,
                Code = model.Code,
            };
            var result = await _httpClient.PostAsJsonAsync("Authenticate/CodeControl", data);
            if (result.IsSuccessStatusCode)
            {
                var handler = new JwtSecurityTokenHandler();
                var response = await result.Content.ReadFromJsonAsync<AccessToken>();
                var token = handler.ReadJwtToken(response.Token);
                var claims = token.Claims.ToList();
                if (response.Token != null)
                {
                    claims.Add(new Claim("Token", response.Token));
                    var claimsIdentity = new ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);
                    var authProps = new AuthenticationProperties
                    {
                        ExpiresUtc = response.Expiration,
                        IsPersistent = true
                    };

                    await HttpContext.SignInAsync(JwtBearerDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProps);
                    //var role = HttpContext.User.FindFirst(ClaimTypes.Role).Value;
                    var role = claims[3].Value.ToString();
                    /* if (role == "Admin")
                         return RedirectToAction("Index", "Home", new { area = "Admin" });
                     if (role == "Parent")
                         return RedirectToAction("Index", "Home", new { area = "Parent" });
                     if (role == "Institutional Authority")
                         return RedirectToAction("Index", "Home", new { area = "Institution" });
                     if (role == "Teacher")
                         return RedirectToAction("Index", "Home", new { area = "Teacher" });
                     if (role == "Guidance Counselor")
                         return RedirectToAction("Index", "Home", new { area = "Counselor" });*/
                    return RedirectToAction("Index", "User");

                }
            }

            ViewData["SmsHataMesaj"] = result.Content.ReadAsStringAsync().Result;
            return View("GetPasswordControl", model);

        }
        [HttpPost]
        public async Task<IActionResult> NewCreateCode(UserForLoginSmsPassDto model)
        {
            model.Code = "111111";
            var result = await _httpClient.PostAsJsonAsync("Authenticate/NewCreateCode", model);
            if (!result.IsSuccessStatusCode)
            {
                ViewData["SmsHataMesaj"] = result.Content.ReadAsStringAsync().Result;
            }
            model.Code = "";
            return View("GetPasswordControl", model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
