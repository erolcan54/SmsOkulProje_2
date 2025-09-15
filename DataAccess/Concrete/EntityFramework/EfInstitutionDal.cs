using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.InstitutionDtos;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfInstitutionDal : EfBaseRepository<Institution, DataContext>, IInstitutionDal
    {
        public async Task<List<DisplayInstitutionDto>> GetListTake5()
        {
            using (var context = new DataContext())
            {
                var result = from institution in context.Institution
                             join city in context.City
                             on institution.CityId equals city.Id
                             join district in context.District
                             on institution.DistrictId equals district.Id
                             orderby institution.Id descending
                             select new DisplayInstitutionDto
                             {
                                 Id = institution.Id,
                                 CityId = city.Id,
                                 DistrictId = district.Id,
                                 CityName=city.CityName,
                                 CreatedDate=institution.CreatedDate,
                                 DeletedDate=institution.DeletedDate,
                                 DistrictName = district.DistrictName,
                                 Email = institution.Email,
                                 InstitutionName = institution.InstitutionName,
                                 Phone = institution.Phone,
                                 UpdatedDate = institution.UpdatedDate                                 
                             };
                return await result.Take(5).ToListAsync();
            }
        }
    }
}
