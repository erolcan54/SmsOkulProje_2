using Entity.Concrete.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concrete
{
    public class InstitutionInUser:BaseEntity
    {
        public int UserId { get; set; }
        public int InstitutionId { get; set; }
    }
}
