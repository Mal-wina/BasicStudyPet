using System.ComponentModel.DataAnnotations;

namespace BasicStudyPet.Models
{
    public enum PetType
    {
        Owl,
        Fox,
        Bunny,
        Wolf
    }
    public class Pet
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        //Validation is in CreatePetViewModel.cs
        public string Name { get; set; } = "";

        public float Weight { get; set; }

        public string IconUrl { get; set; } = "";

        //null! means that it will be set later
        public User PetUser { get; set; } = null!;

        public PetType Type { get; set; }


    }
}