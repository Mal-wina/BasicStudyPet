using BasicStudyPet.Models;

namespace LearningPlatform.Models
{
    public class Tasks
    {
        public int Id { get; set; }

        public int DifficultyId { get; set; } 

        public int ModuleId { get; set; }

        public String CorrectAnswer { get; set; } = "";

        public String Question { get; set; } = "";

        public String Option_1 { get; set; } = "";

        public String Option_2 { get; set; } = "";

        public String Option_3 { get; set; } = "";

        public String Option_4 { get; set; } = "";

    }
}