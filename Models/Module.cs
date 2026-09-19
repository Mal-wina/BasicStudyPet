namespace BasicStudyPet.Models
{
    public class Module
    {

        public int Id { get; set; }

        public int CoinsGranted { get; set; }

        public List<TaskItem> AllTasks { get; set; } = [];

        public List<Progress> AllProgress { get; set; } = [];

    }
}