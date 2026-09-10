namespace BasicStudyPet.Models
{
    public class User
    {
        public int Id { get; set; }
        public int Coins { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime? LastQuestCompletedDate { get; set; }
        public List<QuestAttempt> QuestAttempts { get; set; } = new();
        public List<UserModuleProgress> ModuleProgress { get; set; } = new();
        public string? ProfileImagePath { get; set;}
    }
}




