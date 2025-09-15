using Business.Abstract.Services;
using Entity.Concrete;
using Entity.Dto.UserForLoginPhoneDtos;
using Entity.Dto.UserForLoginSmsPassDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthenticateController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthenticateController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> PhoneControl(UserForLoginPhoneDto model)
        {
            var result = await _authService.PhoneControl(model.Phone);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> CodeControl(UserLoginSmsPassword entity)
        {
            var result = await _authService.CodeControl(entity);
            if (result.Success)
            {
                var user=await _userService.GetByIdAsync(entity.UserId);
                var accessToken = await _authService.CreateAccessToken(user.Data);
                return Ok(accessToken.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> NewCreateCode(UserForLoginSmsPassDto model)
        {
            var result=await _authService.NewCreateCode(model.UserId);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

    }
}
