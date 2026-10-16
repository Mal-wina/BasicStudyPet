
namespace BasicStudyPet.Models;

public class TaskAttemptLog
{

    public int Id { get; set; }

    public int UserId { get; set; }

    public int ModuleTaskId { get; set; }

    public int TaskOptionId { get; set; }

    public bool IsCorrect { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CoinsEarned { get; set; }

}