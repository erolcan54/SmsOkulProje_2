using Entity.Abstract;

namespace Entity.Dto.StudentDtos
{
    public class StudentCreatedDto:IDto
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public int ClassNumberBranchId { get; set; }
        public int InstitutionId { get; set; }
        public bool Gender { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
