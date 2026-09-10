namespace BasicStudyPet.Models
{
    public class Task
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public int ModuleId { get; set; }

        public List<Question> Questions { get; set; } = new();

    }
}