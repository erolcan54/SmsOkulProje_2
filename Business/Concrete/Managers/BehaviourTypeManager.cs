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
    public class BehaviourTypeManager : IBehaviourTypeService
    {
        private readonly IBehaviourTypeDal _behaviourTypeDal;

        public BehaviourTypeManager(IBehaviourTypeDal behaviourTypeDal)
        {
            _behaviourTypeDal = behaviourTypeDal;
        }

        public async Task<IDataResult<BehaviourType>> AddAsync(BehaviourType entity)
        {
            return new SuccessDataResult<BehaviourType>(await _behaviourTypeDal.AddAsync(entity),"BehaviourType eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _behaviourTypeDal.GetAsync(a=>a.Id==id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _behaviourTypeDal.UpdateAsync(t);
                return new SuccessResult("BehaviourType silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<BehaviourType>> GetByIdAsync(int id)
        {
            var t = await _behaviourTypeDal.GetAsync(a => a.Id == id);
            if (t != null)
                return new SuccessDataResult<BehaviourType>(t);
            else return new ErrorDataResult<BehaviourType>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<BehaviourType>>> GetListAsync()
        {
            var t = await _behaviourTypeDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<BehaviourType>>(t);
            else return new ErrorDataResult<List<BehaviourType>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(BehaviourType entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _behaviourTypeDal.UpdateAsync(entity);
            return new SuccessResult("BehaviourType güncellendi.");
        }
    }
}
