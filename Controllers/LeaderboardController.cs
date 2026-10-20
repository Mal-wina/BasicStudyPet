using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Data;
using BasicStudyPet.ViewModels;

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

            int pageSize = 8;
            int totalPets = _context.Pets.Count();

            var pets = _context.Pets
            .OrderByDescending(p => p.WeightGrams)
            .ThenBy(p => p.Id)
            .Skip((page -1)* pageSize)
            .Take(pageSize)
            .ToList();

        var model = new LeaderboardViewModel
        {
            Pets = pets,
            CurrentPage = page,
            HasNextPage = _context.Pets.Count() > page * pageSize,
            TotalPages = (int)Math.Ceiling((double)totalPets / pageSize)
        };

            return View(model);
        }
    }
}