using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class ModuleController : Controller
{
    private readonly StudyPetDbContext _context;

    public ModuleController(StudyPetDbContext context)
    {
        _context = context;
    }

    

    public IActionResult Details(int id)
    {
        var module = _context.Modules.FirstOrDefault(i => i.Id == id);
        if (module == null)
            return NotFound();

        module.AllTasks = _context.Tasks
            .Where(task => task.ModuleId == module.Id)
            .ToList();

        return View(module);
    }

}