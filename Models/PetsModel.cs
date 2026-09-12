namespace LearningPlatform.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } ="";
        public string PetType { get; set; }="";
        public double Weight { get; set; }

        public int PlayerId { get; set; }
    }
}