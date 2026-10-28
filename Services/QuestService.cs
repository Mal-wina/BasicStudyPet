using BasicStudyPet.Data;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;


namespace BasicStudyPet.Services;

public class QuestService
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<QuestService> _logger;

    public QuestService(StudyPetDbContext context, ILogger<QuestService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<List<Quest>> GetTodaysQuests()
    {
        var today = DateTime.UtcNow.Date;
        //creates a seed that will give the same result for the same day
        var rnd = new Random(today.Year * 10000 + today.Month * 100 + today.Day);

        var pool = await _context.Quests
        .OrderBy(q => q.Id)
        .ToListAsync();

        return pool.OrderBy(_ => rnd.Next()).Take(3).ToList();


    }

    public async Task<List<UserQuest>> GetTodaysUserQuests(int userId)
    {
        var today = DateTime.UtcNow.Date;

        var existing = await _context.UserQuests
        .Include(uq => uq.Quest)
        .Where(uq => uq.UserId == userId)
        .ToListAsync();

        if(existing.Any())
            return existing;

        var todaysQuests = await GetTodaysQuests();

        var userQuests = todaysQuests.Select(q => new UserQuest
        {
            UserId = userId,
            Id = q.Id,
            Date = today,
            Progress = 0,
            CompletedAt = null,
            ClaimedAt = null

        }).ToList();

        _context.UserQuests.AddRange(userQuests);
        await _context.SaveChangesAsync();

        foreach(var uq in userQuests)
            uq.DailyQuest = todaysQuests.First(q => q.Id == uq.Id);

    }
}