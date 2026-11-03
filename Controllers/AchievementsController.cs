using BasicStudyPet.Data;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BasicStudyPet.Controllers
{  
    [Authorize]
    public class AchievementsController : Controller
    {
        
        private readonly StudyPetDbContext _context;

        public AchievementsController(StudyPetDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string? searchString, List<AchievementType>? achievementTypes, string? status)
        { 

            var isAuth = User.Identity?.IsAuthenticated;                 // false = auth cookie isn't being recognised
            var claims = User.Claims.Select(c => $"{c.Type} = {c.Value}").ToList();   // inspect these
            //IQueryable<Achievement> achievements = _context.Achievements;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var achievements = _context.Achievements
                .Select(a => new AchievevementViewModel
                {
                    Achievement = a,
                    IsUnlocked = _context.UserAchievements
                    .Any(ua => ua.UserId == userId && ua.AchievementId == a.Id)
                });

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                achievements = achievements
                .Where(a => a.Achievement.Name.Contains(searchString));
            }

            if (achievementTypes != null && achievementTypes.Any())
            {
                achievements = achievements
                .Where(a => achievementTypes.Contains(a.Achievement.AchievementType));
            }

            if (status == "Unlocked")
            {
                achievements = achievements
                .Where(a => a.IsUnlocked);
            }

            if (status == "Locked")
            {
                achievements = achievements
                .Where(a => !a.IsUnlocked);
            }


            return View(await achievements.ToListAsync());
        }
    }
}