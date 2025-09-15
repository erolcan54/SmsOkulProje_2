using Entity.Abstract;

namespace Entity.Dto.StudentDtos
{
    public class StudentUpdatedDto:IDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public int ClassNumberBranchId { get; set; }
        public int InstitutionId { get; set; }
        public bool Gender { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}
