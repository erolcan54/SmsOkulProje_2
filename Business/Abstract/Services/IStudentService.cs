using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IStudentService : IGenericService<Student>
    {
        Task<IDataResult<List<DisplayStudentDto>>> GetListInstitutionId(int institutionId);
        Task<IDataResult<List<DisplayStudentDto>>> GetListClassNumberBranchId(int classNumberBranchId);
    }
}
