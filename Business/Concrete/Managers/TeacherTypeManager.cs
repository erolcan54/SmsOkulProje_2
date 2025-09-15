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
    public class TeacherTypeManager : ITeacherTypeService
    {
        private ITeacherTypeDal _teacherTypeDal;

        public TeacherTypeManager(ITeacherTypeDal teacherTypeDal)
        {
            _teacherTypeDal = teacherTypeDal;
        }

        public async Task<IDataResult<TeacherType>> AddAsync(TeacherType entity)
        {
            return new SuccessDataResult<TeacherType>(await _teacherTypeDal.AddAsync(entity),"TeacherType eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _teacherTypeDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _teacherTypeDal.UpdateAsync(t);
                return new SuccessResult("TeacherType silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<TeacherType>> GetByIdAsync(int id)
        {
            var t = await _teacherTypeDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<TeacherType>(t);
            else
                return new ErrorDataResult<TeacherType>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<TeacherType>>> GetListAsync()
        {
            var t = await _teacherTypeDal.GetListAsync(a => a.Status);
            if (t != null)
            return new SuccessDataResult<List<TeacherType>>(t);
            else
                return new ErrorDataResult<List<TeacherType>>(null,"Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(TeacherType entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _teacherTypeDal.UpdateAsync(entity);
            return new SuccessResult("TeacherType güncellendi.");
        }
    }
}
