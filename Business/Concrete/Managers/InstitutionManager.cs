using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;
using Entity.Dto.InstitutionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class InstitutionManager : IInstitutionService
    {
        private IInstitutionDal _institutionDal;
        public InstitutionManager(IInstitutionDal institutionDal)
        {
            _institutionDal = institutionDal;
        }
        public async Task<IDataResult<Institution>> AddAsync(Institution entity)
        {
            return new SuccessDataResult<Institution>(await _institutionDal.AddAsync(entity), "Institution eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _institutionDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _institutionDal.UpdateAsync(t);
                return new SuccessResult("Institution silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Institution>> GetByIdAsync(int id)
        {
            var t = await _institutionDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<Institution>(t);
            else
                return new ErrorDataResult<Institution>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<int>> GetInstitutionCount()
        {
            var t = await _institutionDal.GetListAsync(a => a.Status);
            return new SuccessDataResult<int>(t.Count, "Kurum Sayısı gönderildi.");
        }

        public async Task<IDataResult<List<Institution>>> GetListAsync()
        {
            var t = await _institutionDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<Institution>>(t);
            else return new ErrorDataResult<List<Institution>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<DisplayInstitutionDto>>> GetListTake5()
        {
            var t = await _institutionDal.GetListTake5();
            if (t != null)
                return new SuccessDataResult<List<DisplayInstitutionDto>>(t);
            else return new ErrorDataResult<List<DisplayInstitutionDto>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(Institution entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _institutionDal.UpdateAsync(entity);
            return new SuccessResult("Institution güncellendi.");
        }
    }
}
