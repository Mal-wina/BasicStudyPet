using BasicStudyPet.Data;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BasicStudyPet.Controllers;

[Authorize]
public class PlayerController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<PlayerController> _logger;
    private readonly UserManager<User> _userManager;

    public PlayerController(StudyPetDbContext context, UserManager<User> userManager, ILogger<PlayerController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;

    }
    public IActionResult Index()
    {
        var userId = _userManager.GetUserId(User)!;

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