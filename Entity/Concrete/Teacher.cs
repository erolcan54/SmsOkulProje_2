using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class Teacher:BaseEntity,IEntity
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public int InstitutionId { get; set; }
        public string Phone { get; set; }
        public int TeacherTypeId { get; set; }
        
    }
}
