using BasicStudyPet.Enums;
namespace BasicStudyPet.Models

{
    public class User
    {

        public int Id { get; set; }

        public string Email { get; set; } = "";
        public string Nickname { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public Role Role { get; set; } = Role.User;
        public int Wallet { get; set; }
        public int Streak { get; set; }
        public int LongestStreak { get; set; }
        public DateOnly? LastActiveDate { get; set; }



        public Pet Pet { get; set; } = null!;
        public List<TaskAttemptLog> TaskAttempts { get; set; } = [];
        public List<UserQuest> Quests { get; set; } = [];
        public List<UserAchievement> Achievements { get; set; } = [];

        public string ProfilePicture { get; set; } = "";

    }
}




