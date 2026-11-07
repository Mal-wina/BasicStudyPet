
namespace BasicStudyPet.ViewModels;
public class ModuleTaskViewModel
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public int DifficultyId { get; set; }

    public string Question { get; set; } = "";

    public int SortOrder { get; set; }

    public string? Explanation { get; set; }

    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";

    public string CorrectOption { get; set; } = "";
}