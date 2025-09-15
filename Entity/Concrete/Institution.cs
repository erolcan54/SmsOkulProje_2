using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class Institution:BaseEntity, IEntity
    {
        public string InstitutionName { get; set; }
        public int CityId { get; set; }
        public int DistrictId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
