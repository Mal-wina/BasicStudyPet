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

        var model = new DashboardViewModel
        {    
            Modules = _context.Modules.ToList(),
            Pets = _context.Pets.ToList(),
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
