using BasicStudyPet.Data;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.Controllers;

public class PlayerController : Controller
{
    private readonly StudyPetDbContext _context;
    //Creating logger
    private readonly ILogger<PlayerController> _logger;

    public PlayerController(StudyPetDbContext context, ILogger<PlayerController> logger)
    {
        _context = context;
        //Initializing logger
        _logger = logger;
    }
    public IActionResult Index()
    {
        var email = User.Identity?.Name;

        var user = _context.Users
        .Include(u => u.Pet)
        .FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            _logger.LogError("[PlayerController] User not found.");
            return NotFound();
        }

        ViewBag.CompletedModules = 5; // testing only
        ViewBag.TotalModules = _context.Modules.Count();
        return View(user);
    }
}