using BasicStudyPet.Enums;

namespace BasicStudyPet.Models
{
    public class Difficulty
    {

        public int Id { get; set; }

        public int DifficultyLevel { get; set; }

        public int CoinsGranted { get; set; }

        public List<Tasks> AllTasks { get; set; } = [];

    }
}