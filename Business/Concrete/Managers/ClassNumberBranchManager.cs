using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class ClassNumberBranchManager : IClassNumberBranchService
    {
        private IClassNumberBranchDal _classNumberBranchDal;

        public ClassNumberBranchManager(IClassNumberBranchDal classNumberBranchDal)
        {
            _classNumberBranchDal = classNumberBranchDal;
        }

        public async Task<IDataResult<ClassNumberBranch>> AddAsync(ClassNumberBranch entity)
        {
            return new SuccessDataResult<ClassNumberBranch>(await _classNumberBranchDal.AddAsync(entity),"ClassNumberBranch eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _classNumberBranchDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _classNumberBranchDal.UpdateAsync(t);
                return new SuccessResult("ClassNumberBranch silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<ClassNumberBranch>> GetByIdAsync(int id)
        {
            var t = await _classNumberBranchDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<ClassNumberBranch>(t);
            else return new ErrorDataResult<ClassNumberBranch>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<ClassNumberBranch>>> GetListAsync()
        {
            var t = await _classNumberBranchDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<ClassNumberBranch>>(t);
            else return new ErrorDataResult<List<ClassNumberBranch>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<ClassNumberBranch>>> GetListByInstitutionIdAsync(int id)
        {
            var t = await _classNumberBranchDal.GetListAsync(a => a.Status && a.InstitutionId == id);
            if (t != null)
                return new SuccessDataResult<List<ClassNumberBranch>>(t);
            else return new ErrorDataResult<List<ClassNumberBranch>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(ClassNumberBranch entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _classNumberBranchDal.UpdateAsync(entity);
            return new SuccessResult("ClassNumberBranch güncellendi.");
        }
    }
}
