using Business.Abstract;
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
    public class BehaviourManager : IBehaviourService
    {
        private readonly IBehaviourDal _behaviourDal;

        public BehaviourManager(IBehaviourDal behaviourDal)
        {
            _behaviourDal = behaviourDal;
        }

        public async Task<IDataResult<Behaviour>> AddAsync(Behaviour entity)
        {
            return new SuccessDataResult<Behaviour>(await _behaviourDal.AddAsync(entity),"Behaviour eklendi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var t = await _behaviourDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                t.Status = false;
                t.DeletedDate = DateTime.Now;
                await _behaviourDal.UpdateAsync(t);
                return new SuccessResult("Behaviour silindi.");
            }
            else
                return new ErrorResult("Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<Behaviour>> GetByIdAsync(int id)
        {
            var t = await _behaviourDal.GetAsync(a => a.Id == id);
            if (t != null)
            {
                return new SuccessDataResult<Behaviour>(t);
            }
            else
                return new ErrorDataResult<Behaviour>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<Behaviour>>> GetListByBehaviourTypeIdAsync(int id)
        {
            var t = await _behaviourDal.GetListAsync(a => a.Status && a.BehaviourTypeId == id);
            if (t != null)
                return new SuccessDataResult<List<Behaviour>>(t);
            else
                return new ErrorDataResult<List<Behaviour>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IDataResult<List<Behaviour>>> GetListAsync()
        {
            var t = await _behaviourDal.GetListAsync(a => a.Status);
            if (t != null)
                return new SuccessDataResult<List<Behaviour>>(t);
            else return new ErrorDataResult<List<Behaviour>>(null, "Kayıt Bulunamadı.");
        }

        public async Task<IResult> UpdateAsync(Behaviour entity)
        {
            entity.UpdatedDate = DateTime.Now;
            await _behaviourDal.UpdateAsync(entity);
            return new SuccessResult("Behaviour güncellendi.");
        }

        public async Task<IDataResult<int>> PositiveBehaviourCount()
        {
            var result = _behaviourDal.PositiveBehaviourCount();
            return new SuccessDataResult<int>(result,"Olumlu davranış sayısı getirildi");
        }

        public async Task<IDataResult<int>> NegativeBehaviourCount()
        {
            var result = _behaviourDal.NegativeBehaviourCount();
            return new SuccessDataResult<int>(result, "Olumsuz davranış sayısı getirildi");
        }
    }
}
