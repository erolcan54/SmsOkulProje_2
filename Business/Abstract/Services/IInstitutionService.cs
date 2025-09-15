using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.InstitutionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IInstitutionService : IGenericService<Institution>
    {
        Task<IDataResult<int>> GetInstitutionCount();
        Task<IDataResult<List<DisplayInstitutionDto>>> GetListTake5();
    }
}
