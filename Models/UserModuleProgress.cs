namespace BasicStudyPet.Models
{
    public class UserModuleProgress
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int ModuleId { get; set; }
        public bool IsCompleted { get; set; }
        public User User { get; set; } = null!;
    }
}