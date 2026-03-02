using MultiTests_Application.Interfaces;
using MultiTests_Application.Interfaces.Repositories;
using MultiTests_Application.Interfaces.Services;

namespace MultiTests_Application.CQRS.Query.Login;

public class LoginQueryHandler(IAuthRepository authRepository, IJwtService jwtService) : IQueryHandler<LoginQuery, string>
{
    public async Task<string> Handle(LoginQuery query)
    {
        var user = await authRepository.Get(query.request.Username);
        if (user is null)
            throw new KeyNotFoundException("User not found");

        var isPasswordCorrect = await authRepository.CheckPassword(user, query.request.Password);

        if(isPasswordCorrect == false)
            throw new UnauthorizedAccessException("Incorrect password");

        var token = jwtService.GenerateToken(user.Id, user.UserName!);
        return token;
    }
}
