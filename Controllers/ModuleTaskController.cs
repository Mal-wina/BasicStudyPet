using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.Controllers;

public class ModuleTaskController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<ModuleTaskController> _logger;

    public ModuleTaskController(StudyPetDbContext context, ILogger<ModuleTaskController> logger)
    {
        _context = context;
        _logger = logger;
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

        var option = await _context.TaskOptions
        .Include(o => o.ModuleTask)
        .FirstOrDefaultAsync(o => o.Id == optionId && o.ModuleTaskId == taskId);


        if (option == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found");
            return NotFound();
        }

        if (option.IsCorrect)
        {
            TempData["AnswerFeedback"] = "Correct answer!";
            var player = _context.Users.Find(3);
            if (player != null)
            {
                var difficulty = await _context.Difficulties.FindAsync(option.ModuleTask.DifficultyId);
                if (difficulty != null)
                {
                    player.Wallet += difficulty.CoinsGranted;
                    await _context.SaveChangesAsync();
                }
            }
        }
        else
        {
            TempData["AnswerFeedback"] = "Incorrect answer.";
        }
        return RedirectToAction("Details", new { id = taskId });
    }

}
