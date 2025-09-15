using Core.DataAccess;
using Entity.Concrete;
using Entity.Dto.InstitutionDtos;

namespace DataAccess.Abstract
{
    public interface IInstitutionDal : IBaseRepository<Institution>
    {
        Task<List<DisplayInstitutionDto>> GetListTake5();
    }
}
