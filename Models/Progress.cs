namespace BasicStudyPet.Models
{
    public class Progress
    {
        public int ModuleId { get; set; }
        public int UserId { get; set; }
        public int Progress { get; set; }
        public DateTime? CompletedAt { get; set; }

    }
}