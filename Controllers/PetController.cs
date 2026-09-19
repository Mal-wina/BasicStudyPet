using BasicStudyPet.Data;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;



public class PetController : Controller
{
    private readonly StudyPetDbContext _context;

    public PetController(StudyPetDbContext context)
    {
        _context = context;
    }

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
            IconUrl = "Delicious Italian dish with a thin crust topped with tomato sauce, cheese, and various toppings.",
        };

        return pet1;
    }

    public IActionResult Create()
    {
        return View(new Pet());
    }

[HttpPost]
public async Task<IActionResult> Create(Pet pet)
{
    if (!ModelState.IsValid)
    {
        return View(pet);
    }

    _context.Pets.Add(pet);
    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Details));
}

[HttpGet]

public IActionResult Edit(int id)
    {
        var pet = _context.Pets.Find(1);
        if (pet == null)
        {
            return NotFound();
        }
        return View(pet);
    }

[HttpPost]
    public IActionResult Edit(Pet pet)
    {
        if (ModelState.IsValid)
        {
            _context.Pets.Update(pet);
            _context.SaveChanges();
            return RedirectToAction(nameof(Details));
        }
        return View(pet);
    }    

[HttpGet]
    public IActionResult Delete(int id)
    {
        var pet = _context.Pets.Find(1);
        if (pet == null)
        {
            return NotFound();
        }
        return View(pet);
    }   

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var pet = _context.Pets.Find(id);

        if (pet == null)
        {
            return NotFound();
        }

        _context.Pets.Remove(pet);
        _context.SaveChanges();

        return RedirectToAction("Create", "Pet");
    } 
}    
