using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers
{
    public class AchievementsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}