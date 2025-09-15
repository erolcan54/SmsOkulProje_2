using Entity.Concrete.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concrete
{
    //Davranış
    public class Behaviour:BaseEntity
    {
        public string BehaviourName { get; set; }
        public int BehaviourTypeId { get; set; }
    }
}
