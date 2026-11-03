using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;
using BasicStudyPet.DAL;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BasicStudyPet.Services;
using System.Security.Cryptography.X509Certificates;

namespace BasicStudyPet.Controllers;

[Authorize]
public class HomeController : Controller
{

    private readonly StudyPetDbContext _context;
    private readonly ILogger<HomeController> _logger;

    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;

    public HomeController(StudyPetDbContext context, ILogger<HomeController> logger, UserManager<User> userManager, QuestService questService)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
        _questService = questService;

    }

    

    [Authorize]
    public async Task<IActionResult> Index()
    {
    
        var userId = _userManager.GetUserId(User)!;

        var currentUser = _context.Users
        .Include(u => u.Pet).FirstOrDefault(u => u.Id == userId);

        if (currentUser == null)
        {
            _logger.LogError("[HomeController] User not found");
            return NotFound();
        }

        var dailyQuests = await _questService.GetTodaysUserQuests(userId);


        var model = new DashboardViewModel
        {
            CurrentUser = currentUser,

            CurrentPet = _context.Pets.FirstOrDefault(p => p.UserId == userId),

            TopPets = _context.Pets.OrderByDescending(p => p.WeightGrams)
                        .Take(4).ToList(),
            Modules = _context.Modules.OrderBy(m => m.Id).ToList(),
            CompletedModules = 5,
            TotalModules = _context.Modules.Count(),
            DailyQuests = dailyQuests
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
