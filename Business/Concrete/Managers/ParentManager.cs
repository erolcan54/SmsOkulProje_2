using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using Entity.Dto.ParentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class ParentManager : IParentService
    {
        private IParentDal _parentDal;

        public ParentManager(IParentDal parentDal)
        {
            _parentDal = parentDal;
        }

        public async Task<IDataResult<Parent>> AddAsync(Parent entity)
        {
            return new SuccessDataResult<Parent>(await _parentDal.AddAsync(entity),"Parent eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _parentDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _parentDal.UpdateAsync(t);
                return new SuccessResult("Parent silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Parent>> GetByIdAsync(int id)
        {
            var t = await _parentDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<Parent>(t);
            else return new ErrorDataResult<Parent>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Parent>> GetByStudentId(int studentId)
        {
            var t = await _parentDal.GetAsync(a => a.StudentId == studentId);
            if (t != null)
                return new SuccessDataResult<Parent>(t);
            else return new ErrorDataResult<Parent>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<Parent>>> GetListAsync()
        {
            var t = await _parentDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<Parent>>(t);
            else
                return new ErrorDataResult<List<Parent>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayParentDto>>> GetListInstitutionId(int institutionId)
        {
            var result = await _parentDal.GetListInstitutionId(institutionId);
            if (result != null)
                return new SuccessDataResult<List<DisplayParentDto>>(result);
            else
                return new ErrorDataResult<List<DisplayParentDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayParentDto>>> GetListInstitutionIdAndClassNumberBranchId(int institutionId, int classNumberBranchId)
        {
            var result = await _parentDal.GetListInstitutionIdAndClassNumberBranchId(institutionId, classNumberBranchId);
            if (result != null)
                return new SuccessDataResult<List<DisplayParentDto>>(result);
            else
                return new ErrorDataResult<List<DisplayParentDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(Parent entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _parentDal.UpdateAsync(entity);
            return new SuccessResult("Parent güncellendi.");
        }
    }
}
