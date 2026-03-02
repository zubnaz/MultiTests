using MultiTests_Domain.Entities;

namespace MultiTests_Application.Interfaces.Repositories;

public interface IAuthRepository
{
    Task Add(UserEntity User, string Password);
    Task<UserEntity?> Get(string Username);
    Task<bool> CheckPassword(UserEntity User, string Password);
}
