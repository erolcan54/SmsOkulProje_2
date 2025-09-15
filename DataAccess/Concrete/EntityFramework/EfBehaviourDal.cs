using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.BehaviourDtos;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfBehaviourDal : EfBaseRepository<Behaviour, DataContext>, IBehaviourDal
    {
        public async Task<List<DisplayBehaviourDto>> GetListByBehaviourTypeIdAsync(int id)
        {
            using (var context = new DataContext())
            {
                var result = from behaviour in context.Behaviour
                             join behaviourType in context.BehaviourType
                             on behaviour.BehaviourTypeId equals behaviourType.Id
                             where behaviourType.Id == id
                             select new DisplayBehaviourDto { 
                                 Id=behaviour.Id,
                                 BehaviourTypeId=behaviourType.Id,
                                 BehaviourName=behaviour.BehaviourName,
                                 BehaviourTypeName=behaviourType.BehaviourTypeName
                             };

                return await result.ToListAsync();
            }
        }

        public int NegativeBehaviourCount()
        {
            using (var context = new DataContext())
            {
                var result = from behaviour in context.Behaviour
                             join behaviourType in context.BehaviourType
                             on behaviour.BehaviourTypeId equals behaviourType.Id
                             where behaviourType.Id == 2 && behaviour.Status==true
                             select new DisplayBehaviourDto
                             {
                                 Id = behaviour.Id,
                                 BehaviourTypeId = behaviourType.Id,
                                 BehaviourName = behaviour.BehaviourName,
                                 BehaviourTypeName = behaviourType.BehaviourTypeName
                             };
                return result.Count();
            }
        }

        public int PositiveBehaviourCount()
        {
            using (var context = new DataContext())
            {
                var result = from behaviour in context.Behaviour
                             join behaviourType in context.BehaviourType
                             on behaviour.BehaviourTypeId equals behaviourType.Id
                             where behaviourType.Id == 1 && behaviour.Status == true
                             select new DisplayBehaviourDto
                             {
                                 Id = behaviour.Id,
                                 BehaviourTypeId = behaviourType.Id,
                                 BehaviourName = behaviour.BehaviourName,
                                 BehaviourTypeName = behaviourType.BehaviourTypeName
                             };
                return result.Count();
            }
        }
    }
}
