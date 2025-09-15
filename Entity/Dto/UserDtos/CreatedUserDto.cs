using Entity.Abstract;

namespace Entity.Dto.UserDtos
{
    public class CreatedUserDto:IDto
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }
    }
}
