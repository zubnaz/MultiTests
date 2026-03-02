using Microsoft.AspNetCore.Identity;

namespace MultiTests_Domain.Entities;

public class UserEntity : IdentityUser<Guid>
{
   public ICollection<TestEntity> OwnTests { get; set; } = new List<TestEntity>();
   public ICollection<UserPassedTestEntity> UserPassedTest { get; set; } = new List<UserPassedTestEntity>();
   public int Rewards { get; set; } = 0;
}
