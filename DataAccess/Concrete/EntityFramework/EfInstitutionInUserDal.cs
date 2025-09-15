using Core.DataAccess;
using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.InstitutionInUserDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfInstitutionInUserDal : EfBaseRepository<InstitutionInUser, DataContext>, IinstitutionInUserDal
    {
        public async Task<List<DisplayInstitutionInUserDto>> GetListByInstitutionId(int institutionId)
        {
            using (var context = new DataContext()) 
            {
                var result = from instutitionUser in context.InstitutionInUser
                             join institution in context.Institution
                             on instutitionUser.InstitutionId equals institution.Id
                             join user in context.User
                             on instutitionUser.UserId equals user.Id
                             where instutitionUser.InstitutionId == institutionId
                             select new DisplayInstitutionInUserDto
                             {
                                 InstitutionId = institutionId,
                                 UserId = user.Id,
                                 CreatedDate = instutitionUser.CreatedDate,
                                 DeletedDate = instutitionUser.DeletedDate,
                                 Id = institutionId,
                                 InstitutionName = institution.InstitutionName,
                                 Name = user.Name,
                                 Surname = user.SurName,
                                 UpdatedDate = instutitionUser.UpdatedDate,
                             };
                return await result.ToListAsync();
            }
        }
    }
}
