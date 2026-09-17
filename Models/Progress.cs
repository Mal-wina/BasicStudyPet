namespace BasicStudyPet.Models
{
    public class Progress
    {
        public int ModuleId { get; set; }
        public int UserId { get; set; }
        public int CompletedModules { get; set; }
        public DateTime? CompletedAt { get; set; }

    }
}