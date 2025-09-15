using Entity.Abstract;
using Entity.Concrete.BaseEntities;

namespace Entity.Concrete
{
    public class UserLoginSmsPassword : BaseEntity,IEntity
    {
        public int UserId { get; set; }
        public string Code { get; set; }
    }
}
