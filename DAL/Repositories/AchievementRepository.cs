

using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class AchievementRepository : IAchievementRepository
{

    private readonly StudyPetDbContext _db;

    private readonly ILogger<AchievementRepository> _logger;


    public AchievementRepository(StudyPetDbContext db, ILogger<AchievementRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public Task<bool> AddUserAchievementsAsync(List<UserAchievement> userAchievements)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Achievement>?> GetAllAsync()
    {
        try
        {
            return await _db.Achievements.Where(a => a.DeletedAt == null).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed when getting all achievements with GetAllAsync()");
            return null;
        }

    }

    public Task<int?> GetProgressAsync(string userId, AchievementType type)
    {
        throw new NotImplementedException();
    }

    public async Task<List<int>?> GetUnlockedAchievementIdsAsync(string userId)
    {
        try
        {
            return await _db.UserAchievements
                .Where(ua => ua.UserId == userId)
                .Select(ua => ua.AchievementId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed when getting unlocked achievements ids for UserId {UserId} with GetUnlockedAchievementIdsAsync()", userId);
            return null;
        }
    }
}