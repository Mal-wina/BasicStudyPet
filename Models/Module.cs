namespace BasicStudyPet.Models
{
    public class Module
    {

        public int ModuleId { get; set; }

        public int CoinsGranted { get; set; }

        public List<Tasks> Tasks { get; set; } = [];


    }
}