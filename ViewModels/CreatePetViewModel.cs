using System.ComponentModel.DataAnnotations;

namespace BasicStudyPet.ViewModels;
public class CreatePetViewModel
{
    [Required(ErrorMessage = "The name is required")]
    [RegularExpression(@"[a-zA-ZæøåÆØÅ ]{3,20}", ErrorMessage = "The name must be letters between 3 and 20 characters long")]
    public string Name {get; set;} = "";
}