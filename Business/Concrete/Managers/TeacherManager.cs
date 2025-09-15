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
    public class TeacherManager : ITeacherService
    {
        private ITeacherDal _teacherDal;

        public TeacherManager(ITeacherDal teacherDal)
        {
            _teacherDal = teacherDal;
        }
        public async Task<IDataResult<Teacher>> AddAsync(Teacher entity)
        {
            return new SuccessDataResult<Teacher>(await _teacherDal.AddAsync(entity),"Teacher eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _teacherDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _teacherDal.UpdateAsync(t);
                return new SuccessResult("Teacher silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Teacher>> GetByIdAsync(int id)
        {
            var t = await _teacherDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<Teacher>(t);
            else return new ErrorDataResult<Teacher>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<Teacher>>> GetListAsync()
        {
            var t = await _teacherDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<Teacher>>(t);
            else
                return new ErrorDataResult<List<Teacher>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(Teacher entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _teacherDal.UpdateAsync(entity);
            return new SuccessResult("Teacher güncellendi.");
        }
    }
}
