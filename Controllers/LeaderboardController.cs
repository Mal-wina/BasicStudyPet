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

        public IActionResult Index(int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            int pageSize = 10;

            var pets = _context.Pets
            .OrderByDescending(p => p.Weight)
            .ThenBy(p => p.Id)
            .Skip((page -1) * pageSize)
            .Take(pageSize)
            .ToList();

            ViewBag.Page = page;
            ViewBag.HasNextPage = _context.Pets.Count() > page * pageSize;

            return View(pets);
        }
    }
}