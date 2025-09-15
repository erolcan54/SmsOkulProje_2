using Core.Utilities.Results;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IClassNumberBranchService : IGenericService<ClassNumberBranch>
    {
        Task<IDataResult<List<ClassNumberBranch>>> GetListByInstitutionIdAsync(int id);
    }
}
