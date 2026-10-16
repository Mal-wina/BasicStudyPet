using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class TaskItemController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<TaskItemController> _logger;

    public TaskItemController(StudyPetDbContext context, ILogger<TaskItemController> logger)
    {
        _context = context;
        _logger = logger;
    }
    public IActionResult Details(int id)
    {
        List<ModuleTask> items = _context.Tasks.ToList();
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            _logger.LogError("[TaskItemController] Item not found");
            return NotFound();
        }
        return View(item);
    }


    [HttpPost]
    public IActionResult SubmitAnswer(int taskId, string selectedAnswer)
    {
        var task = _context.Tasks.Find(taskId);

        if (task == null)
        {
            _logger.LogError("[TaskItemController] Task not found");
            return NotFound();
        }

        string answer = selectedAnswer switch
        {
            "A" => task.Option_1,
            "B" => task.Option_2,
            "C" => task.Option_3,
            "D" => task.Option_4,
            _ => ""
        };

        if (answer == task.CorrectAnswer)
        {
            TempData["AnswerFeedback"] = "Correct answer!";
            var player = _context.Users.Find(3);
            if (player != null)
            {
                var difficulty = _context.Difficulties.Find(task.DifficultyId);
                if (difficulty != null)
                {
                    player.Wallet += difficulty.CoinsGranted;
                    _context.SaveChanges();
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
