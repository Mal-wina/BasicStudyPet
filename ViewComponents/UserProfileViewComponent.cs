using BasicStudyPet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.ViewComponents;

public class UserProfileViewComponent : ViewComponent
{
    private readonly StudyPetDbContext _context;

    public UserProfileViewComponent(StudyPetDbContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var email = User.Identity?.Name;

        var user = _context.Users
        .FirstOrDefault(u => u.Email == email);

        return View(user);
    }
}