using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class Parent:BaseEntity, IEntity
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }
        public int StudentId { get; set; }
    }
}
