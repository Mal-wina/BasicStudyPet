using BasicStudyPet.Models;
using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.IO.Compression;
using BasicStudyPet.Enums;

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


    [Authorize]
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

    [HttpGet]
    [Authorize(Roles ="Admin")]
    public IActionResult Create()
    {
        if(_context.Modules.Count() >=12)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(Module module)
    {
        if(_context.Modules.Count() >= 12)
        {
            ModelState.AddModelError("", "The maximum number of modules is 12.");
            return View(module);
        }
        if(!ModelState.IsValid)
        {
            return View(module);
        }

        _context.Modules.Add(module);
        _context.SaveChanges();

        return RedirectToAction("Details", new { id = module.Id });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var module = _context.Modules.Find(id);

        if(module == null)
        {
            return NotFound();
        }

        return View(module);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(Module module)
    {
        if(!ModelState.IsValid)
        {
            return View(module);
        }

        _context.Modules.Update(module);
        _context.SaveChanges();

        return RedirectToAction("Details", new {id = module.Id });
    }


    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteConfirmed(int id)
    {
        var module = _context.Modules.Find(id);

        if(module == null)
        {
            return NotFound();
        }

        _context.Modules.Remove(module);
        _context.SaveChanges();

        return RedirectToAction("Index", "Home");
    }
}
