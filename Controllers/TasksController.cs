using BasicStudyPet.Models;
using LearningPlatform.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearningPlatform.Controllers;

public class TasksController : Controller
{
    public IActionResult Details()
    {
        var task = GetTaskMock();
        return View(task);
    }

    private Tasks GetTaskMock()
    {
        var task1 = new Tasks
        {
            Id = 1,
            DifficultyId = 1,
            ModuleId = 3,
            CorrectAnswer = "Yes",
            Question = "Pizza?",
            Option_1 = "Yes",
            Option_2 = "Yes",
            Option_3 = "Yes",
            Option_4 = "Yes",
        };

        return task1;
    }

}
