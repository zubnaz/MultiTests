namespace MultiTests_Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(Guid UserId, string Username);
}
