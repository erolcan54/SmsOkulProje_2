using Core.Utilities.Results;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IUserService : IGenericService<User>
    {
        public Task<IDataResult<User>> UserPhonecontrol(string phone);
        public Task<IDataResult<User>> GetByUserPhone(string phone);
        public Task<IDataResult<List<OperationClaim>>> GetClaims(int userId);
        public Task<IDataResult<int>> GetUserCount();

    }
}
