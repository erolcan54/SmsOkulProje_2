using Business.Abstract.Services;
using Core.Utilities.GenerateCodeCreate;
using Core.Utilities.Results;
using Core.Utilities.Security.JWT;
using Entity.Concrete;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class AuthManager : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IUserLoginSmsPasswordService _userLoginSmsPasswordService;
        private TokenOptions _appSettings;
        private ITokenHelper _tokenHelper;
        public AuthManager(IUserService userService, IUserLoginSmsPasswordService userLoginSmsPasswordService, IOptions<TokenOptions> appSettings, ITokenHelper tokenHelper)
        {
            _userService = userService;
            _userLoginSmsPasswordService = userLoginSmsPasswordService;
            _appSettings = appSettings.Value;
            _tokenHelper = tokenHelper;
        }

        public async Task<IDataResult<UserLoginSmsPassword>> CodeControl(UserLoginSmsPassword entity)
        {
            var result=await _userLoginSmsPasswordService.UserSmsCodeControl(entity);
            if (result.Success)
                return new SuccessDataResult<UserLoginSmsPassword>(result.Data);
            return new ErrorDataResult<UserLoginSmsPassword>(result.Message);
        }

        public async Task<IDataResult<AccessToken>> CreateAccessToken(User entity)
        {
            var claims=await _userService.GetClaims(entity.Id);
            var accessToken = _tokenHelper.CreateToken(entity, claims.Data);
            return new SuccessDataResult<AccessToken>(accessToken);
        }

        public async Task<IDataResult<User>> NewCreateCode(int userId)
        {
            var smsCodeEntity=await _userLoginSmsPasswordService.GetByUserId(userId);
            if (smsCodeEntity.Success)
            {
                var res=await _userLoginSmsPasswordService.DeleteAsync(smsCodeEntity.Data.Id);
            }
            UserLoginSmsPassword entity =  new UserLoginSmsPassword()
            {
                UserId = userId,
                Code = CodeCreate.SixCodeCreate().ToString()  
            };
            var result=await _userLoginSmsPasswordService.AddAsync(entity);
            var user=await _userService.GetByIdAsync(userId);
            if (result.Success)
                return new SuccessDataResult<User>(user.Data,"Yeni sms şifresi gönderildi.");
            return new ErrorDataResult<User>("Yeni SMS şifresi gönderilirken bir hata oluştu.");
        }

        public async Task<IDataResult<User>> PhoneControl(string phone)
        {
            if (!PhoneCharacterControl(phone)) {
                return new ErrorDataResult<User>("Telefon numarası karakter sayısı 10 olmalı!");
            }
            var result=await _userService.UserPhonecontrol(phone);
            if (result.Success)
            {
                if (result.Data.Status)
                {
                    UserLoginSmsPassword entity = new UserLoginSmsPassword()
                    {
                        UserId = result.Data.Id,
                        Code = CodeCreate.SixCodeCreate().ToString()
                    };
                    var smsCodeAdd = await _userLoginSmsPasswordService.AddAsync(entity);
                    if(smsCodeAdd.Success)
                        return new SuccessDataResult<User>(result.Data);
                    return new ErrorDataResult<User>("SMS şifresi gönderilirken bir hata oluştu.");
                }
                return new ErrorDataResult<User>("Kullanıcı bulunamadı.");
                
            }
            return new ErrorDataResult<User>(result.Message);
        }

        public bool PhoneCharacterControl(string phone) { 
            if(phone.Length!=10)
                return false;
            return true;
        }

    }
}
