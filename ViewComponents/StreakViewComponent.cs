using BasicStudyPet.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace BasicStudyPet.ViewComponents;

public class StreakViewComponent : ViewComponent
{
    private readonly UserManager<User> _userManager;

    public StreakViewComponent(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(UserClaimsPrincipal);

        return View(user);
    }
}