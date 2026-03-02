using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace MultiTests_Domain.Entities;

public class QuestionEntity
{
    public Guid Id { get; set; }
    public bool IsSeveralAnswers { get; set; } = false;

    [Range(1,3)]
    [Required]
    public int Reward { get; set; }
    [MaxLength(500)]
    [MinLength(10)]
    [Required]
    public required string Description { get; set; }
    [AllowNull]
    public string? Image { get; set; }
    public ICollection<AnswerEntity> Answers { get; set; } = new List<AnswerEntity>();
    public Guid TestId { get; set; }
    public required TestEntity Test { get; set; }
}
