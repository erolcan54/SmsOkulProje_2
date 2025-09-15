using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.BehaviourDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IBehaviourService : IGenericService<Behaviour>
    {
        Task<IDataResult<List<Behaviour>>> GetListByBehaviourTypeIdAsync(int id);
        Task<IDataResult<int>> PositiveBehaviourCount();
        Task<IDataResult<int>> NegativeBehaviourCount();
    }
}
