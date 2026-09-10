namespace BasicStudyPet.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public int User_id {get; set; }

        public string Name { get; set; } = "";

        public float Weight { get; set; }

        public string Icon_url { get; set; } = "";

    }
}