using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class ClassNumberBranch:BaseEntity, IEntity
    {
        public string ClassName { get; set; }
        public string ClassBranch { get; set; }
        public int InstitutionId { get; set; }
    }
}
