using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using Entity.Dto.InstitutionInUserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class InstitutionInUserManager: IinstitutionInUserService
    {
        private IinstitutionInUserDal _institutionInUserDal;

        public InstitutionInUserManager(IinstitutionInUserDal institutionInUserDal)
        {
            _institutionInUserDal = institutionInUserDal;
        }

        public async Task<IDataResult<InstitutionInUser>> AddAsync(InstitutionInUser entity)
        {
            return new SuccessDataResult<InstitutionInUser>(await _institutionInUserDal.AddAsync(entity),"InstitutionInUser eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _institutionInUserDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _institutionInUserDal.UpdateAsync(t);
                return new SuccessResult("InstitutionInUser silindi.");
            }
            else
                return new ErrorResult("Kayıt bulunamadı.");
        }

        public async Task<IDataResult<InstitutionInUser>> GetByIdAsync(int id)
        {
            var t = await _institutionInUserDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                return new SuccessDataResult<InstitutionInUser>(t);
            }
            else
                return new ErrorDataResult<InstitutionInUser>(null, "Kayıt bulunamadı.");

        }

        public async Task<IDataResult<List<InstitutionInUser>>> GetListAsync()
        {
            var t = await _institutionInUserDal.GetListAsync(a => a.Status);
            if (t != null)
            {
                return new SuccessDataResult<List<InstitutionInUser>>(t);
            }
            else
                return new ErrorDataResult<List<InstitutionInUser>>(null, "Kayıt bulunamadı.");

        }

        public async Task<IDataResult<List<DisplayInstitutionInUserDto>>> GetListByInstitutionId(int institutionId)
        {
            var result=await _institutionInUserDal.GetListByInstitutionId(institutionId);
            if(result != null)
                return new SuccessDataResult<List<DisplayInstitutionInUserDto>>(result);
            return new ErrorDataResult<List<DisplayInstitutionInUserDto>>("Kurumunuzda kullanıcı yoktur.");
        }

        public async Task<IResult> UpdateAsync(InstitutionInUser entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _institutionInUserDal.UpdateAsync(entity);
            return new SuccessResult("InstitutionInUser güncellendi.");
        }
    }
}
