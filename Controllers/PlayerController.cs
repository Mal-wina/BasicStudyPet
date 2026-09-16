using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

public class PlayerController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}