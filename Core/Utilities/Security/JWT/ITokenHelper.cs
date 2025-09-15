using Entity.Concrete;

namespace Core.Utilities.Security.JWT
{
    public interface ITokenHelper
    {
        AccessToken CreateToken(User kullanici, List<OperationClaim> operationClaims);
    }
}
