using Microsoft.AspNetCore.Identity;
using MultiTests_Application.Interfaces.Repositories;
using MultiTests_Domain.Entities;
using MultiTests_Infrastructure.Context;

namespace MultiTests_Infrastructure.Repositories;

public class AuthRepository(UserManager<UserEntity> manager) : IAuthRepository
{
    public async Task Add(UserEntity User, string Password)
    {
        var result = await manager.CreateAsync(User, Password);
        if(!result.Succeeded)
            throw new Exception(result.Errors.FirstOrDefault()!.Description);
    }
    public async Task<UserEntity?> Get(string Username)
    {
        var user = await manager.FindByNameAsync(Username);
        return user;
    }
    public async Task<bool> CheckPassword(UserEntity User, string Password)
    {
       return await manager.CheckPasswordAsync(User, Password);
    }
}
