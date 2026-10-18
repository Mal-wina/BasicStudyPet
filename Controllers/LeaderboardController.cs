using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Data;
using SQLitePCL;
using BasicStudyPet.Models;

namespace BasicStudyPet.Controllers
{
    public class LeaderboardController : Controller
    {
        private readonly StudyPetDbContext _context;
        public LeaderboardController(StudyPetDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pets = _context.Pets
            .OrderByDescending(p => p.WeightGrams)
            .ThenBy(p => p.Id)
            .ToList();

            return View(pets);
        }
    }
}