using BasicStudyPet.Models;
using BasicStudyPet.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using BasicStudyPet.Services;
using BasicStudyPet.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BasicStudyPet.ViewModels;

namespace BasicStudyPet.Controllers;

[Authorize]
public class ModuleTaskController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<ModuleTaskController> _logger;
    private readonly AchievementService _achievements;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;
    private readonly StreakService _streakService;

    public ModuleTaskController(StudyPetDbContext context, UserManager<User> userManager, ILogger<ModuleTaskController> logger, AchievementService achievements, QuestService questService, StreakService streakService)
    {
        _context = context;
        _logger = logger;
        _userManager = userManager;
        _achievements = achievements;
        _questService = questService;
        _streakService = streakService;
    }
    public IActionResult Details(int id)
    {
        var task = _context.ModuleTasks
        .Include(t => t.Options)
        .FirstOrDefault(i => i.Id == id);


        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }
        return View(task);
    }


    [HttpPost]
    public async Task<IActionResult> SubmitAnswer(int moduleId, Dictionary<int, int> answers)
    {
        //TODO: Need to check for earlier attemps in TaskAttempLog

        var userId = _userManager.GetUserId(User)!;

        foreach (var answer in answers)
        {
            int taskId = answer.Key;
            int optionId = answer.Value;

        var option = await _context.TaskOptions
        .Include(o => o.ModuleTask)
        .FirstOrDefaultAsync(o => o.Id == optionId && o.ModuleTaskId == taskId);


        if (option == null)
        {
            _logger.LogError("[ModuleTaskController] Option not found for TaskId {TaskId} and OptionId {OptionId}", taskId, optionId);
            
            continue;
        }

        if(option.IsCorrect)
            {
                TempData[$"AnswerFeedback_{taskId}"] = "Correct Answer!";
            }
            else
            {
                TempData[$"AnswerFeedback_{taskId}"] = $"Incorrect answer.";
            }

        bool hasEarlierAttempts = await _context.TaskAttemptLog
            .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId);

        bool alreadySolved = await _context.TaskAttemptLog
            .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId && a.IsCorrect);
        
        bool isFirstTryCorrect = option.IsCorrect && !hasEarlierAttempts;

        int coinsEarned = 0;

        if (option.IsCorrect)
        {
            if (!alreadySolved)   // only reward the first time the task is solved
            {
                var player = await _context.Users.FindAsync(userId);
                var difficulty = await _context.Difficulties.FindAsync(option.ModuleTask.DifficultyId);
                if (player != null && difficulty != null)
                {   
                    coinsEarned = difficulty.CoinsGranted;
                    player.Wallet += difficulty.CoinsGranted;
                    await _questService.RecordProgress(userId, QuestType.CoinsEarned, difficulty.CoinsGranted);
                }    
            }
        }
        // FIXED: log the attempt so earlier attempts can be detected next time
        _context.TaskAttemptLog.Add(new TaskAttemptLog
        {
            UserId = userId,
            ModuleTaskId = taskId,
            TaskOptionId = optionId,
            IsCorrect = option.IsCorrect,
            CoinsEarned = coinsEarned
        });

        await _context.SaveChangesAsync();

        if (option.IsCorrect && !alreadySolved)
        {
            var player = await _context.Users.FindAsync(userId);

            if (player != null)
            {
                _streakService.UpdateStreak(player);
                await _context.SaveChangesAsync();
            }
            await _questService.RecordProgress(userId, QuestType.CompleteTasks, 1);
        }
    
        if (isFirstTryCorrect)
        {
        await _questService.RecordProgress(userId, QuestType.FirstTryCorrect, 1);
            }
        }

            if (await IsModuleCompletedAsync(userId, moduleId))
            {
                TempData["ModuleCompleted"] = "You completed the module!";
                await _questService.RecordProgress(userId, QuestType.CompleteModules, 1);
            }
        await _achievements.CheckAchievementsAsync(userId, AchievementType.TasksCompleted);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.FirstTryCorrect);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.ModulesCompleted);

        return RedirectToAction("Details", "Module", new { id = moduleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create(int moduleId)
    {
        PopulateDropdowns();

        var model = new ModuleTaskViewModel
        {
            ModuleId = moduleId
        };

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Create(ModuleTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropdowns();
            return View(model);
        }

        var task = new ModuleTask
        {
            ModuleId = model.ModuleId,
            DifficultyId = model.DifficultyId,
            Question = model.Question,
            SortOrder = model.SortOrder,
            Explanation = model.Explanation
        };

        task.Options.Add(new TaskOption
        {
            Text = model.OptionA,
            IsCorrect = model.CorrectOption == "A"
        });

         task.Options.Add(new TaskOption
        {
            Text = model.OptionB,
            IsCorrect = model.CorrectOption == "B"
        });

         task.Options.Add(new TaskOption
        {
            Text = model.OptionC,
            IsCorrect = model.CorrectOption == "C"
        });

         task.Options.Add(new TaskOption
        {
            Text = model.OptionD,
            IsCorrect = model.CorrectOption == "D"
        });

        _context.ModuleTasks.Add(task);
        _context.SaveChanges();

        return RedirectToAction("Details", "Module", new { id = task.ModuleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var task = _context.ModuleTasks.Find(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }

        PopulateDropdowns();
        return View(task);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Edit(ModuleTask task)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropdowns();
            return View(task);
        }

        var existing = _context.ModuleTasks.Find(task.Id);
        if (existing == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }

        existing.ModuleId = task.ModuleId;
        existing.DifficultyId = task.DifficultyId;
        existing.Question = task.Question;
        existing.SortOrder = task.SortOrder;
        existing.Explanation = task.Explanation;
        _context.SaveChanges();

        return RedirectToAction("Details", "Module", new { id = existing.ModuleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var task = _context.ModuleTasks.Find(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }
        return View(task);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var task = _context.ModuleTasks.Find(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }

        _context.SaveChanges();

        return RedirectToAction("Details", "Module", new { id = task.ModuleId });
    }

    private void PopulateDropdowns()
    {
        ViewBag.Modules = new SelectList(_context.Modules, "Id", "Name");
        ViewBag.Difficulties = new SelectList(_context.Difficulties, "Id", "DifficultyLevel");
    }

    public async Task<bool> IsModuleCompletedAsync(string userId, int moduleId)
{
    // all task IDs in the module
    var taskIds = await _context.ModuleTasks
        .Where(t => t.ModuleId == moduleId)
        .Select(t => t.Id)
        .ToListAsync();

    if (taskIds.Count == 0)
        return false; 

    // how many of those tasks the user has solved at least once
    var solvedCount = await _context.TaskAttemptLog
        .Where(a => a.UserId == userId
                 && a.IsCorrect
                 && a.ModuleTaskId != null
                 && taskIds.Contains(a.ModuleTaskId.Value))
        .Select(a => a.ModuleTaskId)
        .Distinct()
        .CountAsync();

    return solvedCount == taskIds.Count;
}

}
