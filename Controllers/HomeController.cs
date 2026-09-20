using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;
using BasicStudyPet.Data;
using BasicStudyPet.ViewModels;

namespace BasicStudyPet.Controllers;

public class HomeController : Controller
{

    private readonly StudyPetDbContext _context;

    public HomeController(StudyPetDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    { 
        int userId = 1;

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
