using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;
using BasicStudyPet.Data;
using BasicStudyPet.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BasicStudyPet.Controllers;

[Authorize]
public class HomeController : Controller
{

    private readonly StudyPetDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(StudyPetDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var email = User.Identity?.Name;

        var currentUser = _context.Users.Include(u => u.Pet).FirstOrDefault(u => u.Email == email);

        if (currentUser == null)
        {
            _logger.LogError("[HomeController] User not found");
            return NotFound();
        }

        int userId = currentUser.Id;

        var model = new DashboardViewModel
        {
            CurrentUser = _context.Users.Find(userId),

            CurrentPet = _context.Pets.FirstOrDefault(p => p.UserId == userId),

            TopPets = _context.Pets.OrderByDescending(p => p.WeightGrams)
                        .Take(4).ToList(),
            Modules = _context.Modules.OrderBy(m => m.Id).ToList(),
            CompletedModules = 5,
            TotalModules = _context.Modules.Count()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
