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
            return NotFound();
        return View(item);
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
