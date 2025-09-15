using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using Entity.Dto.StudentBehaviourDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class StudentBehaviourManager : IStudentBehaviourService
    {
        private IStudentBehaviourDal _studenBehaviourDal;
        public StudentBehaviourManager(IStudentBehaviourDal studenBehaviourDal)
        {
            _studenBehaviourDal = studenBehaviourDal;
        }
        public async Task<IDataResult<StudentBehaviour>> AddAsync(StudentBehaviour entity)
        {
            return new SuccessDataResult<StudentBehaviour>(await _studenBehaviourDal.AddAsync(entity),"StudentBehaviour eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _studenBehaviourDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _studenBehaviourDal.UpdateAsync(t);
                return new SuccessResult("StudentBehaviour silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<StudentBehaviour>> GetByIdAsync(int id)
        {
            var t = await _studenBehaviourDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<StudentBehaviour>(t);
            else return new ErrorDataResult<StudentBehaviour>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<StudentBehaviour>>> GetListAsync()
        {
            var t = await _studenBehaviourDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<StudentBehaviour>>(t);
            else
                return new ErrorDataResult<List<StudentBehaviour>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByBehaviourId(int behaviourId)
        {
            var result = await _studenBehaviourDal.GetListByBehaviourId(behaviourId);
            if (result != null)
                return new SuccessDataResult<List<DisplayStudentBehaviourDto>>(result);
            else
                return new ErrorDataResult<List<DisplayStudentBehaviourDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByStudentId(int studentId)
        {
            var result = await _studenBehaviourDal.GetListByStudentId(studentId);
            if (result != null)
            return new SuccessDataResult<List<DisplayStudentBehaviourDto>>(result);
            else return new ErrorDataResult<List<DisplayStudentBehaviourDto>>(null,"Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayStudentBehaviourDto>>> GetListByStudentIdAndTeacherId(int studentId, int teacherId)
        {
            var result = await _studenBehaviourDal.GetListByStudentIdAndTeacherId(studentId, teacherId);
            if (result != null)
                return new SuccessDataResult<List<DisplayStudentBehaviourDto>>(result);
            else
                return new ErrorDataResult<List<DisplayStudentBehaviourDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(StudentBehaviour entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _studenBehaviourDal.UpdateAsync(entity);
            return new SuccessResult("StudentBehaviour güncellendi.");
        }
    }
}
