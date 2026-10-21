using BasicStudyPet.Data;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.Controllers
{
    public class AchievementsController : Controller
    {
        private readonly StudyPetDbContext _context;
        public AchievementsController(StudyPetDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string? searchString, List<AchievementType>? achievementTypes)
        { 
            IQueryable<Achievement> achievements = _context.Achievements;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                achievements = achievements
                .Where(a => a.Name.Contains(searchString));
            }

            if (achievementTypes != null && achievementTypes.Any())
            {
                achievements = achievements
                .Where(a => achievementTypes.Contains(a.AchievementType));
            }

            return View(await achievements.ToListAsync());
        }
    }
}