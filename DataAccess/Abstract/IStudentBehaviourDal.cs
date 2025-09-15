using Core.DataAccess;
using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.StudentBehaviourDtos;

namespace DataAccess.Abstract
{
    public interface IStudentBehaviourDal : IBaseRepository<StudentBehaviour>
    {
        Task<List<DisplayStudentBehaviourDto>> GetListByStudentId(int studentId);
        Task<List<DisplayStudentBehaviourDto>> GetListByStudentIdAndTeacherId(int studentId, int teacherId);
        Task<List<DisplayStudentBehaviourDto>> GetListByBehaviourId(int behaviourId);
    }
}
