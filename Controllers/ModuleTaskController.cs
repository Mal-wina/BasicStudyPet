using BasicStudyPet.Models;
using BasicStudyPet.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using BasicStudyPet.Services;
using BasicStudyPet.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BasicStudyPet.DAL.Repositories;

namespace BasicStudyPet.Controllers;

[Authorize]
public class ModuleTaskController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<ModuleTaskController> _logger;
    private readonly AchievementService _achievements;

    private readonly IModuleTaskRepository _moduleTaskRepository;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;

    public ModuleTaskController(StudyPetDbContext context, IModuleTaskRepository moduleTaskRepository, UserManager<User> userManager, ILogger<ModuleTaskController> logger, AchievementService achievements, QuestService questService)
    {
        _context = context;
        _moduleTaskRepository = moduleTaskRepository;
        _logger = logger;
        _userManager = userManager;
        _achievements = achievements;
        _questService = questService;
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
    public async Task<IActionResult> SubmitAnswer(int taskId, int optionId)
    {
        //TODO: Need to check for earlier attemps in TaskAttempLog

        var userId = _userManager.GetUserId(User)!;

        var option = await _moduleTaskRepository.GetOptionWithTaskAsync(taskId, optionId);

        if (option == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }

        bool hasEarlierAttempts = await _context.TaskAttemptLog
            .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId);

        bool alreadySolved = await _context.TaskAttemptLog
            .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId && a.IsCorrect);

        bool isFirstTryCorrect = option.IsCorrect && !hasEarlierAttempts;

        int coinsEarned = 0;

        if (option.IsCorrect)
        {
            TempData["AnswerFeedback"] = "Correct answer!";

            if (!alreadySolved)   // only reward the first time the task is solved
            {
                var player = await _context.Users.FindAsync(userId);
                var difficulty = await _context.Difficulties.FindAsync(option.ModuleTask.DifficultyId);
                if (player != null && difficulty != null)
                {
                    player.Wallet += difficulty.CoinsGranted;
                    await _questService.RecordProgress(userId, QuestType.CoinsEarned, difficulty.CoinsGranted);
                }

            }
        }
        else
        {
            TempData["AnswerFeedback"] = "Incorrect answer.";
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
            await _questService.RecordProgress(userId, QuestType.CompleteTasks, 1);

            var moduleId = option.ModuleTask.ModuleId;
            if (await IsModuleCompletedAsync(userId, moduleId))
            {
                TempData["ModuleCompleted"] = "You completed the module!";
                await _questService.RecordProgress(userId, QuestType.CompleteModules, 1);
            }
        }


        if (isFirstTryCorrect)
            await _questService.RecordProgress(userId, QuestType.FirstTryCorrect, 1);

        await _achievements.CheckAchievementsAsync(userId, AchievementType.TasksCompleted);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.FirstTryCorrect);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.ModulesCompleted);

        return RedirectToAction("Details", new { id = taskId });
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateDropdowns();
        return View();
    }

    [HttpPost]
    public IActionResult Create(ModuleTask task)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropdowns();
            return View(task);
        }

        _context.ModuleTasks.Add(task);
        _context.SaveChanges();

        return RedirectToAction("Details", "Module", new { id = task.ModuleId });
    }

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
