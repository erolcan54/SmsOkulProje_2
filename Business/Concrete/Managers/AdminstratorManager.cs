using Business.Abstract;
using Business.Abstract.Services;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete.Managers
{
    public class AdminstratorManager : IAdministratorService
    {
        private IAdministratorDal _administratorDal;
        private IUserService _userService;
        private IUserOperationClaimService _userOperationClaimService;
        private IUserLoginSmsPasswordService _userLoginSmsPasswordService;
        private IOperationClaimService _operationClaimService;

        public AdminstratorManager(IAdministratorDal administratorDal, IUserService userService, IUserOperationClaimService userOperationClaimService, IUserLoginSmsPasswordService userLoginSmsPasswordService, IOperationClaimService operationClaimService)
        {
            _administratorDal = administratorDal;
            _userService = userService;
            _userOperationClaimService = userOperationClaimService;
            _userLoginSmsPasswordService = userLoginSmsPasswordService;
            _operationClaimService = operationClaimService;
        }

        public async Task<IDataResult<Administrator>> AddAsync(Administrator entity)
        {
            var result=await _administratorDal.AddAsync(entity);
            if(result!=null)
            {
                User user=new User();
                user.Status=true;
                user.SurName=entity.SurName;
                user.Phone=entity.Phone;
                user.Name=entity.Name;
                var userResult=await _userService.AddAsync(user);
                if (userResult.Success)
                {
                    var userClaims = await _operationClaimService.GetListAsync();
                    UserOperationClaim userOperationClaim = new UserOperationClaim();
                    userOperationClaim.OperationClaimId = userClaims.Data.Single(a => a.Name == "Admin").Id;
                    userOperationClaim.UserId = userResult.Data.Id;
                    await _userOperationClaimService.AddAsync(userOperationClaim);
                }
            }
            return new SuccessDataResult<Administrator>(result,"Administrator eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _administratorDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _administratorDal.UpdateAsync(t);
                var user = await _userService.GetByUserPhone(t.Phone);
                await _userService.DeleteAsync(user.Data.Id);
                await _userOperationClaimService.DeleteListUserId(user.Data.Id);
                var smsId=await _userLoginSmsPasswordService.GetByUserId(user.Data.Id);
                if(smsId.Data != null)
                    await _userLoginSmsPasswordService.DeleteAsync(smsId.Data.Id);
                return new SuccessResult("Administrator silindi.");
            }
            else
                return new ErrorResult("Kayıt bulunamadı.");
        }

        public async Task<IDataResult<Administrator>> GetByIdAsync(int id)
        {
            var t = await _administratorDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                return new SuccessDataResult<Administrator>(t);
            }
            else
                return new ErrorDataResult<Administrator>(null, "Kayıt bulunamadı.");

        }

        public async Task<IDataResult<List<Administrator>>> GetListAsync()
        {
            var t = await _administratorDal.GetListAsync(a => a.Status);
            if (t != null)
            {
                return new SuccessDataResult<List<Administrator>>(t);
            }
            else
                return new ErrorDataResult<List<Administrator>>(null, "Kayıt bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(Administrator entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _administratorDal.UpdateAsync(entity);
            return new SuccessResult("Administrator güncellendi.");
        }

    }
}
