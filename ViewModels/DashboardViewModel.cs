using BasicStudyPet.Models;

namespace BasicStudyPet.ViewModels
{
    public class DashboardViewModel
    {
        public User? CurrentUser { get; set; }
        public Pet? CurrentPet { get; set; }
        public List<Pet> TopPets { get; set; } = new();
        public int CompletedModules { get; set; }
        public int TotalModules { get; set; }

        public List<UserQuest> UserQuests { get; set; } = new();

        public List<Module> Modules { get; set; } = new();

        public List<Achievement> UnlockedAchievements { get; set; } = new();

    }
}