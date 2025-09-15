using Core.DataAccess;
using Entity.Concrete;
using Entity.Dto.ParentDtos;

namespace DataAccess.Abstract
{
    public interface IParentDal : IBaseRepository<Parent>
    {
        Task<List<DisplayParentDto>> GetListInstitutionId(int institutionId);
        Task<List<DisplayParentDto>> GetListInstitutionIdAndClassNumberBranchId(int institutionId, int classNumberBranchId);
    }
}
