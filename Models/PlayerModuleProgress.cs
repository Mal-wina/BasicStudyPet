namespace BasicStudyPet.Models
{
    public class PlayerModuleProgress
    {
        public int Id { get; set; }

        public int PlayerId { get; set; }

        public int ModuleId { get; set; }
        public bool isCompleted { get; set; }
        public Player Player { get; set; } = null!;
    }
}