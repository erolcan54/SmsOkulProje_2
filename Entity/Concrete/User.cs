using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class User:BaseEntity, IEntity
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }

    }
}
