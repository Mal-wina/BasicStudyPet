using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class ModuleController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<ModuleController> _logger;

    public ModuleController(StudyPetDbContext context, ILogger<ModuleController> logger)
    {
        _context = context;
        _logger = logger;
    }

    

    public IActionResult Details(int id)
    {
        var module = _context.Modules.FirstOrDefault(i => i.Id == id);
        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found");
            return NotFound();   
        }

        module.AllTasks = _context.Tasks
            .Where(task => task.ModuleId == module.Id)
            .ToList();

        return View(module);
    }

}