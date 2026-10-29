using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Data;
using BasicStudyPet.ViewModels;
using Microsoft.EntityFrameworkCore;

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

            var students = _context.Pets.Where(p => p.User.Role == Enums.Role.User);

            int totalPets = students.Count();

            var pets = students
            .OrderByDescending(p => p.WeightGrams)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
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