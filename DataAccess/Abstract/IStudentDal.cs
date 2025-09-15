using Core.DataAccess;
using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.StudentDtos;

namespace DataAccess.Abstract
{
    public interface IStudentDal : IBaseRepository<Student>
    {
        Task<List<DisplayStudentDto>> GetListInstitutionId(int institutionId);
        Task<List<DisplayStudentDto>> GetListClassNumberBranchId(int classNumberBranchId);
    }
}
