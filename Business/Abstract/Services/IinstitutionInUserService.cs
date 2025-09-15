using Core.Utilities.Results;
using Entity.Concrete;
using Entity.Dto.InstitutionInUserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract.Services
{
    public interface IinstitutionInUserService : IGenericService<InstitutionInUser>
    {
        Task<IDataResult<List<DisplayInstitutionInUserDto>>> GetListByInstitutionId(int institutionId);
    }
}
