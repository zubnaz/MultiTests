using System.ComponentModel.DataAnnotations;

namespace MultiTests_Domain.Entities;

public class AnswerEntity
{
    public Guid Id { get; set; }

    [MaxLength(250)]
    [MinLength(1)]
    [Required]
    public required string Description { get; set; }
    public bool IsTrue { get; set; }
    public Guid QuestionId { get; set; }
    public required QuestionEntity Question { get; set; }
}
