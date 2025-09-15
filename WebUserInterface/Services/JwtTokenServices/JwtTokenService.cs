using System.Security.Claims;

namespace WebUserInterface.Services.JwtTokenServices
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public JwtTokenService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string? GetUserToken => _contextAccessor.HttpContext.User.Identity.IsAuthenticated == true ? _contextAccessor.HttpContext.User.Claims.FirstOrDefault(a => a.Type == "Token").Value : null;

        public string? GetUserId => _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;

        public string? GetUserName => _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.Name).Value;

        public string? GetUserSurname => _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.Surname).Value;

        public string? GetUserRole => _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role).Value;
    }
}
