using Core.DataAccess;
using Entity.Concrete;

namespace DataAccess.Abstract
{
    public interface IUserDal :IBaseRepository<User>
    {
        Task<List<OperationClaim>> GetClaims(int userId);
    }
}
