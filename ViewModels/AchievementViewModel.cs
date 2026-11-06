using BasicStudyPet.Models;

namespace BasicStudyPet;

public class AchievementViewModel
{
    public Achievement Achievement { get; set; } = null!;

    public bool IsUnlocked { get; set; }

}