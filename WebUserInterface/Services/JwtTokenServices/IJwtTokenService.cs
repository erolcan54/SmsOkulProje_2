namespace WebUserInterface.Services.JwtTokenServices
{
    public interface IJwtTokenService
    {
        public string? GetUserToken { get; }
        public string? GetUserId { get; }
        public string? GetUserName { get; }
        public string? GetUserSurname { get; }
        public string? GetUserRole { get; }
    }
}
