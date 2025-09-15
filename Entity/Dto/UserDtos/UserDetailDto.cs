using Entity.Abstract;

namespace Entity.Dto.UserDtos
{
    public class UserDetailDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }
    }
}
