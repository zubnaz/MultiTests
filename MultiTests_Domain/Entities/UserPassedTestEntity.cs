namespace MultiTests_Domain.Entities;


public class UserPassedTestEntity
{

    public Guid UserId { get; set; }
    public required UserEntity User { get; set; }

    public Guid TestId { get; set; }
    public required TestEntity Test { get; set; }

    public DateTime PassDate { get; set; } = DateTime.UtcNow;
    public int Reward { get; set; }
}
