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
    public class TeacherClassNumberBranchManager : ITeacherClassNumberBranchService
    {
        private ITeacherClassNumberBranchDal _teacherClassNumberBranchDal;

        public TeacherClassNumberBranchManager(ITeacherClassNumberBranchDal teacherClassNumberBranchDal)
        {
            _teacherClassNumberBranchDal = teacherClassNumberBranchDal;
        }

        public async Task<IDataResult<TeacherClassNumberBranch>> AddAsync(TeacherClassNumberBranch entity)
        {
            return new SuccessDataResult<TeacherClassNumberBranch>(await _teacherClassNumberBranchDal.AddAsync(entity),"Teacher Class Number Branch eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _teacherClassNumberBranchDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _teacherClassNumberBranchDal.UpdateAsync(t);
                return new SuccessResult("TeacherClassNumberBranch silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<TeacherClassNumberBranch>> GetByIdAsync(int id)
        {
            var t = await _teacherClassNumberBranchDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<TeacherClassNumberBranch>(t);
            else
                return new ErrorDataResult<TeacherClassNumberBranch>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<TeacherClassNumberBranch>>> GetListAsync()
        {
            var t = await _teacherClassNumberBranchDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<TeacherClassNumberBranch>>(t);
            else
                return new ErrorDataResult<List<TeacherClassNumberBranch>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(TeacherClassNumberBranch entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _teacherClassNumberBranchDal.UpdateAsync(entity);
            return new SuccessResult("TeacherClassNumberBranch güncellendi.");
        }
    }
}
