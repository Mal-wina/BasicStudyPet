using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.IO.Compression;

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
        var module = _context.Modules
        .Include(m => m.AllTasks)
        .ThenInclude(t => t.Options)
        .FirstOrDefault(i => i.Id == id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found");
            return NotFound();
        }

        module.AllTasks = _context.ModuleTasks
            .Where(task => task.ModuleId == module.Id)
            .ToList();

        return View(module);
    }

    public IActionResult Create()
    {
        //teacher logic
    }

    public IActionResult Edit(int id)
    {
        // teacher logic
    }

    public IActionResult Delete(int id)
    {
        
    }

}