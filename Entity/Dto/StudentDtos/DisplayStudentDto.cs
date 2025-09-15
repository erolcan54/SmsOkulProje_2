using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto.StudentDtos
{
    public class DisplayStudentDto
    {
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public int ClassNumberBranchId { get; set; }
        public string ClassName { get; set; }
        public string ClassBranch { get; set; }
        public int InstitutionId { get; set; }
        public string InstitutionName { get; set; }
        public string? StudentNumber { get; set; }
    }
}
