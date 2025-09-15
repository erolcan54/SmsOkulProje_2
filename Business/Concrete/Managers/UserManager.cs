using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class UserManager : IUserService
    {
        private IUserDal _userDal;

        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public async Task<IDataResult<User>> AddAsync(User entity)
        {
            var result = await UserPhonecontrol(entity.Phone);
            if(result.Success)
                return new ErrorDataResult<User>(null,"Telefon numarası sistemde kayıtlı. Lütfen başka bir telefon numarası yazınız.");
            return new SuccessDataResult<User>(await _userDal.AddAsync(entity),"User eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _userDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _userDal.UpdateAsync(t);
                return new SuccessResult("User silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<User>> GetByIdAsync(int id)
        {
            var t = await _userDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<User>(t);
            else return new ErrorDataResult<User>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<User>> GetByUserPhone(string phone)
        {
            var result = await _userDal.GetAsync(a => a.Phone == phone && a.Status);
            if (result != null)
                return new SuccessDataResult<User>(result, "User getirildi.");
            return new ErrorDataResult<User>(null, "User bulunamadı.");
        }

        public async Task<IDataResult<List<OperationClaim>>> GetClaims(int userId)
        {
            return new SuccessDataResult<List<OperationClaim>>(await _userDal.GetClaims(userId));
        }

        public async Task<IDataResult<List<User>>> GetListAsync()
        {
            var t = await _userDal.GetListAsync(a => a.Status);
            if (t != null)
            return new SuccessDataResult<List<User>>(t);
            else return new ErrorDataResult<List<User>>(null,"Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<int>> GetUserCount()
        {
            var t=await _userDal.GetListAsync(a=>a.Status);
            return new SuccessDataResult<int>(t.Count(), "Kullanıcı sayısı gönderildi.");
        }

        public async Task<IResult> UpdateAsync(User entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _userDal.UpdateAsync(entity);
            return new SuccessResult("User güncellendi.");
        }

        public async Task<IDataResult<User>> UserPhonecontrol(string phone)
        {
            var result=await _userDal.GetAsync(a=>a.Phone==phone && a.Status);
            if(result != null)
                return new SuccessDataResult<User>(result);
            return new ErrorDataResult<User>(null, "Kullanıcı bulunamadı.");

        }

    }
}
