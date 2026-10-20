using BasicStudyPet.Models;

namespace BasicStudyPet.ViewModels;

public class LeaderboardViewModel
{
    public List<Pet> Pets { get; set; } = new();

    public int CurrentPage { get; set; }

    public bool HasNextPage { get; set; }

    public int TotalPages { get; set; }
}