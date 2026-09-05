namespace BasicStudyPet.Models
{
    public class QuestAttempt
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public int QuestId { get; set; }
        public int AttemptNumber { get; set; }
        public int CorrectAnswers { get; set; }
        public int CoinsEarned { get; set; }
        public DateTime CompletedAt { get; set; }

    }
}