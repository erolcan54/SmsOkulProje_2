using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto.ParentDtos
{
    public class DisplayParentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSurname { get; set; }
        public string StudentNumber { get; set; }
        public int InstitutionId { get; set; }
        public int ClassNumberBranchId { get; set; }
        public string ClassName { get; set; }
        public string ClassBranch { get; set; }

    }
}
