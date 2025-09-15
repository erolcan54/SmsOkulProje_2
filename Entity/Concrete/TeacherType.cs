using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class TeacherType:BaseEntity,IEntity
    {
        public string TeacherTypeName { get; set; }
    }
}
