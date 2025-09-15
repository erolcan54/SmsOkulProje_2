using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using Entity.Dto.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class StudentManager : IStudentService
    {
        private IStudentDal _studentDal;

        public StudentManager(IStudentDal studentDal)
        {
            _studentDal = studentDal;
        }

        public async Task<IDataResult<Student>> AddAsync(Student entity)
        {
            return new SuccessDataResult<Student>(await _studentDal.AddAsync(entity),"Administrator eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _studentDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _studentDal.UpdateAsync(t);
                return new SuccessResult("Student silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Student>> GetByIdAsync(int id)
        {
            var t = await _studentDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<Student>(t);
            else return new ErrorDataResult<Student>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Student>> GetByStudentNumber(string studentNumber)
        {
            var result = await _studentDal.GetAsync(a => a.StudentNumber == studentNumber);
            if (result != null)
                return new SuccessDataResult<Student>(result);
            else return new ErrorDataResult<Student>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<Student>>> GetListAsync()
        {
            var t = await _studentDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<Student>>(t);
            else return new ErrorDataResult<List<Student>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayStudentDto>>> GetListClassNumberBranchId(int classNumberBranchId)
        {
            var result = await _studentDal.GetListClassNumberBranchId(classNumberBranchId);
            if (result != null)
                return new SuccessDataResult<List<DisplayStudentDto>>(result);
            else
                return new ErrorDataResult<List<DisplayStudentDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayStudentDto>>> GetListInstitutionId(int institutionId)
        {
            var result = await _studentDal.GetListInstitutionId(institutionId);
            if (result != null)
            return new SuccessDataResult<List<DisplayStudentDto>>(result);
            else
                return new ErrorDataResult<List<DisplayStudentDto>>(null, "Kayıt Bulanamadı.");
        }

        public async Task<IResult> UpdateAsync(Student entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _studentDal.UpdateAsync(entity);
            return new SuccessResult("Student güncellendi.");
        }
    }
}
