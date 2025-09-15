using Core.DataAccess;
using Entity.Concrete;
using Entity.Dto.InstitutionInUserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IinstitutionInUserDal:IBaseRepository<InstitutionInUser>
    {
        Task<List<DisplayInstitutionInUserDto>> GetListByInstitutionId(int institutionId);
    }
}
