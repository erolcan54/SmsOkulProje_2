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
    public class UserOperationClaimManager : IUserOperationClaimService
    {
        private IUserOperationClaimDal _userOperationClaimDal;

        public UserOperationClaimManager(IUserOperationClaimDal userOperationClaimDal)
        {
            _userOperationClaimDal = userOperationClaimDal;
        }
        public async Task<IDataResult<UserOperationClaim>> AddAsync(UserOperationClaim entity)
        {
            return new SuccessDataResult<UserOperationClaim>(await _userOperationClaimDal.AddAsync(entity),"UserOperationClaim eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _userOperationClaimDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _userOperationClaimDal.UpdateAsync(t);
                return new SuccessResult("UserOperationClaim silindi.");
            }
            else
                return new ErrorResult("Kayıt bulunamadı.");
        }

        public async Task<IResult> DeleteListUserId(int userId)
        {
            var t = await _userOperationClaimDal.GetListAsync(a=>a.UserId==userId);
            if (t != null)
            {
                foreach (var item in t) { 
                    await _userOperationClaimDal.DeleteAsync(item);
                }
                return new SuccessResult("Kullanıcıya ait yetkiler silindi.");
            }
            return new ErrorResult("Kullanıcının yetkileri bulunamadı.");
        }

        public async Task<IDataResult<UserOperationClaim>> GetByIdAsync(int id)
        {
            var t = await _userOperationClaimDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                return new SuccessDataResult<UserOperationClaim>(t);
            }
            else
                return new ErrorDataResult<UserOperationClaim>(null, "Kayıt bulunamadı.");
        }

        public async Task<IDataResult<List<UserOperationClaim>>> GetByListUserId(int userId)
        {
            var t=await _userOperationClaimDal.GetListAsync(a => a.UserId == userId);
            if(t!= null)
                return new SuccessDataResult<List<UserOperationClaim>>(t);
            return new ErrorDataResult<List<UserOperationClaim>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<UserOperationClaim>>> GetListAsync()
        {
            var t = await _userOperationClaimDal.GetListAsync(a => a.Status);
            if (t != null)
            {
                return new SuccessDataResult<List<UserOperationClaim>>(t);
            }
            else
                return new ErrorDataResult<List<UserOperationClaim>>(null, "Kayıt bulunamadı.");

        }

        public async Task<IResult> UpdateAsync(UserOperationClaim entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _userOperationClaimDal.UpdateAsync(entity);
            return new SuccessResult("UserOperationClaim güncellendi.");
        }
    }
}
