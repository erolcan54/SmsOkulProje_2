using Core.Utilities.Results;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IUserLoginSmsPasswordService : IGenericService<UserLoginSmsPassword>
    {
        public Task<IDataResult<UserLoginSmsPassword>> UserSmsCodeControl(UserLoginSmsPassword userLogin);
        public Task<IDataResult<UserLoginSmsPassword>> GetByUserId(int userId);
    }
}
