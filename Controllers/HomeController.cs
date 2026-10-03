using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;
using BasicStudyPet.Data;
using BasicStudyPet.ViewModels;

namespace BasicStudyPet.Controllers;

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
        int userId = 3;

        var currentUser = _context.Users.Find(userId);

        if (currentUser == null)
        {
            _logger.LogError("[HomeController] User not found");
            return NotFound();
        }

        var model = new DashboardViewModel
        {    
            CurrentUser = _context.Users.Find(userId),

            CurrentPet = _context.Pets.FirstOrDefault(p => p.UserId == userId),

            TopPets = _context.Pets.OrderByDescending(p => p.Weight)
                        .Take(3).ToList(),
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
