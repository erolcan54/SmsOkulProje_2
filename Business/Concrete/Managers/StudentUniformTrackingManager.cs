using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class StudentUniformTrackingManager : IStudentUniformTrackingService
    {
        private IStudentUniformTrackingDal _studentUniformTrackingDal;
        public StudentUniformTrackingManager(IStudentUniformTrackingDal studentUniformTrackingDal)
        {
            _studentUniformTrackingDal=studentUniformTrackingDal;
        }
        public async Task<IDataResult<StudentUniformTracking>> AddAsync(StudentUniformTracking entity)
        {
            return new SuccessDataResult<StudentUniformTracking>(await _studentUniformTrackingDal.AddAsync(entity),"Student Uniform Tracking eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _studentUniformTrackingDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _studentUniformTrackingDal.UpdateAsync(t);
                return new SuccessResult("StudentUniformTracking silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<StudentUniformTracking>> GetByIdAsync(int id)
        {
            var t = await _studentUniformTrackingDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<StudentUniformTracking>(t);
            else
                return new ErrorDataResult<StudentUniformTracking>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<StudentUniformTracking>>> GetListAsync()
        {
            var t = await _studentUniformTrackingDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<StudentUniformTracking>>(t);
            else
                return new ErrorDataResult<List<StudentUniformTracking>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(StudentUniformTracking entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _studentUniformTrackingDal.UpdateAsync(entity);
            return new SuccessResult("StudentUniformTracking güncellendi.");
        }
    }
}
