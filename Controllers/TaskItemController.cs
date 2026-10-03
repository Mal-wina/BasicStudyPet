using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class TaskItemController : Controller
{
    private readonly StudyPetDbContext _context;

    public TaskItemController(StudyPetDbContext context)
    {
        _context = context;
    }
    public IActionResult Details(int id)
    {
        List<TaskItem> items = _context.Tasks.ToList();
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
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


    private TaskItem GetTaskMock()
    {
        var task1 = new TaskItem
        {
            Id = 1,
            DifficultyId = 1,
            ModuleId = 3,
            CorrectAnswer = "B",
            Question = "2+2?",
            Option_1 = "3",
            Option_2 = "4",
            Option_3 = "5",
            Option_4 = "6",
        };

        return task1;
    }

}
