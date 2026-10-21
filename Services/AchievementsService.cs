using BasicStudyPet.Data;

public class AchievementService
{
    private readonly StudyPetDbContext _context;

    public AchievementService(StudyPetDbContext context)
    {
        _context = context;
    }

    public async Task CheckAchievmentsAsync(int userId)
    {
        //load user's stats, check achievments condiiton
        //add the logic for all of the achievments
        //add row in UserAchievment for each one earned
    }
}