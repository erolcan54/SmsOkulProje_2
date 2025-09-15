using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.StudentBehaviourDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IStudentBehaviourService : IGenericService<StudentBehaviour>
    {
        Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByStudentId(int studentId);
        Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByStudentIdAndTeacherId(int studentId, int teacherId);
        Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByBehaviourId(int behaviourId);
    }
}
