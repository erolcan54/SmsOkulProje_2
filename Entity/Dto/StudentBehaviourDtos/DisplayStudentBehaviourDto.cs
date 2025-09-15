using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto.StudentBehaviourDtos
{
    public class DisplayStudentBehaviourDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSurname { get; set; }
        public string StudentClassName { get; set; }
        public string StudentBranchName { get; set; }
        public int BehaviourId { get; set; }
        public string BehaviourName { get; set; }
        public int BehaviourTypeId { get; set; }
        public string BehaviourTypeName { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string TeacherSurname { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool Status { get; set; }

    }
}
