namespace BasicStudyPet.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Name { get; set; } = "";

        public float Weight { get; set; }

        public string IconUrl { get; set; } = "";

        //null! means that it will be set later
        public User PetUser { get; set; } = null!;

    }
}