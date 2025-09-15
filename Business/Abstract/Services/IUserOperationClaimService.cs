using Core.Utilities.Results;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public  interface IUserOperationClaimService : IGenericService<UserOperationClaim>
    {
        public Task<IDataResult<List<UserOperationClaim>>> GetByListUserId(int userId);
        public Task<IResult> DeleteListUserId(int userId);
    }
}
