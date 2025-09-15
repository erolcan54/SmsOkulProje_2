using Entity.Concrete.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concrete
{
    public class TeacherClassNumberBranch : BaseEntity
    {
        public int TeacherId { get; set; }
        public int ClassNumberBranchId { get; set; }

    }
}
