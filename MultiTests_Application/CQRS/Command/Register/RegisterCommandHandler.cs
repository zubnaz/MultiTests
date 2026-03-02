using MultiTests_Application.Interfaces;
using MultiTests_Application.Interfaces.Repositories;
using MultiTests_Application.Interfaces.Services;
using MultiTests_Domain.Entities;

namespace MultiTests_Application.CQRS.Command.Register;

public class RegisterCommandHandler(IAuthRepository authRepository, IJwtService jwtService) : ICommandHandler<RegisterCommand, string>
{
    public async Task<string> Handle(RegisterCommand command)
    {    
        var newUser = new UserEntity
       {
           Id = Guid.NewGuid(),
           UserName = command.request.Username
       };
       await authRepository.Add(newUser, command.request.Password);

        var token = jwtService.GenerateToken(newUser.Id, newUser.UserName);
        return token;
    }
}
