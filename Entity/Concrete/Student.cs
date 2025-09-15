using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class Student:BaseEntity, IEntity
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public int ClassNumberBranchId { get; set; }
        public int InstitutionId { get; set; }
        //public bool Gender { get; set; }
        public string? StudentNumber { get; set; }

    }
}
