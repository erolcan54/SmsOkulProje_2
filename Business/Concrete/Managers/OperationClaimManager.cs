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
    public class OperationClaimManager : IOperationClaimService
    {
        private readonly IOperationClaimDal _operationClaimDal;

        public OperationClaimManager(IOperationClaimDal operationClaimDal)
        {
            _operationClaimDal = operationClaimDal;
        }

        public async Task<IDataResult<OperationClaim>> AddAsync(OperationClaim entity)
        {
            return new SuccessDataResult<OperationClaim>(await _operationClaimDal.AddAsync(entity),"OperationClaim eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _operationClaimDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _operationClaimDal.UpdateAsync(t);
                return new SuccessResult("OperationClaim silindi.");
            }
            else
                return new ErrorResult("Kayıt bulunamadı.");
        }

        public async Task<IDataResult<OperationClaim>> GetByIdAsync(int id)
        {
            var t = await _operationClaimDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                return new SuccessDataResult<OperationClaim>(t);
            }
            else
                return new ErrorDataResult<OperationClaim>(null, "Kayıt bulunamadı.");

        }

        public async Task<IDataResult<List<OperationClaim>>> GetListAsync()
        {
            var t = await _operationClaimDal.GetListAsync(a => a.Status);
            if (t != null)
            {
                return new SuccessDataResult<List<OperationClaim>>(t);
            }
            else
                return new ErrorDataResult<List<OperationClaim>>(null, "Kayıt bulunamadı.");

        }

        public async Task<IResult> UpdateAsync(OperationClaim entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _operationClaimDal.UpdateAsync(entity);
            return new SuccessResult("OperationClaim güncellendi.");
        }
    }
}
