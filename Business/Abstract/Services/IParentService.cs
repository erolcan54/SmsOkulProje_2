using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.ParentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IParentService : IGenericService<Parent>
    {
        Task<IDataResult<Parent>> GetByStudentId(int studentId);
        Task<IDataResult<List<DisplayParentDto>>> GetListInstitutionId(int institutionId);
        Task<IDataResult<List<DisplayParentDto>>> GetListInstitutionIdAndClassNumberBranchId(int institutionId,int classNumberBranchId);
    }
}
