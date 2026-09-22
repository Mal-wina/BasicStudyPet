using BasicStudyPet.Data;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.Controllers;

public class PlayerController : Controller
{
    private readonly StudyPetDbContext _context;

    public PlayerController(StudyPetDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        int userId = 3;

        var user = _context.Users
        .Include(u => u.UserPet)
        .FirstOrDefault(u => u.Id == userId);
        
        if(user == null)
        {
            return NotFound();
        }

        ViewBag.CompletedModules = 5; // testing only
        ViewBag.TotalModules = _context.Modules.Count();
        return View(user);
    }
}