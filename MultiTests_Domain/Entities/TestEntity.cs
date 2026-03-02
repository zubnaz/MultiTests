using System.ComponentModel.DataAnnotations;

namespace MultiTests_Domain.Entities;

public class TestEntity
{
    public Guid Id { get; set; }
    [MaxLength(100)]
    [MinLength(1)]
    [Required]
    public required string Name { get; set; }
    public Guid UserId { get; set; }
    public required UserEntity User { get; set; }
    public ICollection<QuestionEntity> Questions { get; set; } = new List<QuestionEntity>();
    public ICollection<UserPassedTestEntity> UserPassedTest { get; set; } = new List<UserPassedTestEntity>();
}
