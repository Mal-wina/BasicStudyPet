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

            var adminRoleId = _context.Roles.Where(r => r.Name == "Admin").Select(r => r.Id);

            var students = _context.Pets.Where(p => !_context
            .UserRoles.Any(ur => ur.UserId == p.UserId && adminRoleId.Contains(ur.RoleId)));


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
                HasNextPage = totalPets > page * pageSize,
                TotalPages = (int)Math.Ceiling((double)totalPets / pageSize)
            };

            return View(model);
        }
    }
}