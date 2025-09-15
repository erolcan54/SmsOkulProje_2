using Core.Utilities.Results;
using Core.Utilities.Security.JWT;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IAuthService
    {
        Task<IDataResult<User>> PhoneControl(string phone);
        Task<IDataResult<UserLoginSmsPassword>> CodeControl(UserLoginSmsPassword entity);
        Task<IDataResult<User>> NewCreateCode(int userId);
        Task<IDataResult<AccessToken>> CreateAccessToken(User entity);
    }
}
