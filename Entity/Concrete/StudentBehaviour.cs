using Entity.Concrete.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concrete
{
    //Öğrenci Davranışı
    public class StudentBehaviour:BaseEntity
    {
        public int StudentId { get; set; }
        public int BehaviourId { get; set; }
        public int BehaviourTypeId { get; set; }
        public int TeacherId { get; set; }
    }
}
