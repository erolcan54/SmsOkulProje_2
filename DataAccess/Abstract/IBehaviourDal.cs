using Core.DataAccess;
using Entity.Concrete;
using Entity.Dto.BehaviourDtos;

namespace DataAccess.Abstract
{
    public interface IBehaviourDal : IBaseRepository<Behaviour>
    {
        Task<List<DisplayBehaviourDto>> GetListByBehaviourTypeIdAsync(int id);
        int PositiveBehaviourCount();
        int NegativeBehaviourCount();
    }
}
