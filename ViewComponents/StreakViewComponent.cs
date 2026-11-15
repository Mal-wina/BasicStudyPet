using BasicStudyPet.Models;
using BasicStudyPet.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace BasicStudyPet.ViewComponents;

public class StreakViewComponent : ViewComponent
{
    private readonly UserManager<User> _userManager;
    private readonly StreakService _streakService;

    public StreakViewComponent(UserManager<User> userManager, StreakService streakService)
    {
        _userManager = userManager;
        _streakService = streakService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(UserClaimsPrincipal);
        if (user == null) return Content(string.Empty);

        return View(_streakService.GetCurrentStreak(user));
    }
}