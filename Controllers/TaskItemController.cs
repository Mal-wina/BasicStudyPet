using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class TaskItemController : Controller
{
    public IActionResult Details()
    {
        var task = GetTaskMock();
        return View(task);
    }

    private TaskItem GetTaskMock()
    {
        var task1 = new TaskItem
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
