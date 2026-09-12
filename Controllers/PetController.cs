using LearningPlatform.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearningPlatform.Controllers;

public class PetController : Controller
{
    public IActionResult Details()
    {
        var pet = GetUsersPetMock();
        return View(pet);
    }

    private Pet? GetUsersPetMock()
    {
        var pet1 = new Pet
        {
            Id = 1,
            Name = "Pizza",
            Weight = 150,
            PetType = "Delicious Italian dish with a thin crust topped with tomato sauce, cheese, and various toppings.",
        };

        return pet1;
    }

}
