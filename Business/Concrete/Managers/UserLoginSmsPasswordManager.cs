using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entity.Abstract;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class UserLoginSmsPasswordManager : IUserLoginSmsPasswordService
    {
        private IUserLoginSmsPasswordDal _userLoginSmsPasswordDal;

        public UserLoginSmsPasswordManager(IUserLoginSmsPasswordDal userLoginSmsPasswordDal)
        {
            _userLoginSmsPasswordDal = userLoginSmsPasswordDal;
        }
        public async Task<IDataResult<UserLoginSmsPassword>> AddAsync(UserLoginSmsPassword entity)
        {
            await DeletePreviousPasswords(entity.UserId);
            return new SuccessDataResult<UserLoginSmsPassword>(await _userLoginSmsPasswordDal.AddAsync(entity),"UserLoginSmsPassword eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _userLoginSmsPasswordDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                await _userLoginSmsPasswordDal.DeleteAsync(t);
                return new SuccessResult("UserLoginSmsPassword silindi.");
            }
            else return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<UserLoginSmsPassword>> GetByIdAsync(int id)
        {
            var t = await _userLoginSmsPasswordDal.GetAsync(a => a.Id == id && a.Status);
            if (t != null)
                return new SuccessDataResult<UserLoginSmsPassword>(t);
            else return new ErrorDataResult<UserLoginSmsPassword>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<UserLoginSmsPassword>> GetByUserId(int userId)
        {
            var result = await _userLoginSmsPasswordDal.GetListAsync(a => a.UserId == userId && a.Status);
            var data = result.OrderByDescending(a => a.Id).Take(1);
            if (result != null)
                return new SuccessDataResult<UserLoginSmsPassword>(data.FirstOrDefault());
            return new ErrorDataResult<UserLoginSmsPassword>("Kullanıcıya ait sms şifresi bulunamadı.");
        }

        public IResult GetDatetimePasswordControl(DateTime dateTime)
        {
            double minute = (DateTime.Now - dateTime).TotalMinutes;
            if (minute < 3)
                return new SuccessResult("Şifre süresi geçmemiş.");
            return new ErrorResult("Şifre süresi geçmiş !");
        }

        public async Task<IDataResult<List<UserLoginSmsPassword>>> GetListAsync()
        {
            var t = await _userLoginSmsPasswordDal.GetListAsync(a => a.Status);
            if (t != null)
            return new SuccessDataResult<List<UserLoginSmsPassword>>(t);
            else return new ErrorDataResult<List<UserLoginSmsPassword>>(null,"Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(UserLoginSmsPassword entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _userLoginSmsPasswordDal.UpdateAsync(entity);
            return new SuccessResult("UserLoginSmsPassword güncellendi.");
        }

        public async Task<IDataResult<UserLoginSmsPassword>> UserSmsCodeControl(UserLoginSmsPassword userLogin)
        {
            var result =await _userLoginSmsPasswordDal.GetAsync(a=>a.UserId==userLogin.UserId && a.Code==userLogin.Code && a.Status);

            if (result == null)
            {
                return new ErrorDataResult<UserLoginSmsPassword>("Şifre doğrulaması yapılamadı !");
            }

            IResult control = GetDatetimePasswordControl(result.CreatedDate);
            if (!control.Success)
            {
                return new ErrorDataResult<UserLoginSmsPassword>(control.Message);
            }
            return new SuccessDataResult<UserLoginSmsPassword>(result,"Şifre doğrulaması yapıldı.");
        }

        public async Task<bool> DeletePreviousPasswords(int userId) {
            var result = await _userLoginSmsPasswordDal.GetListAsync(a => a.UserId == userId && a.Status);
            foreach (var item in result)
            {
                _userLoginSmsPasswordDal.DeleteAsync(item);
            }
            return true;
        }
    }
}
