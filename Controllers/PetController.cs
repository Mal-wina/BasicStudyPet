using BasicStudyPet.Data;
using BasicStudyPet.Models;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;



public class PetController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<PetController> _logger;

    public PetController(StudyPetDbContext context, ILogger<PetController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        const int userId = 3;
        var pet = _context.Pets.FirstOrDefault(p => p.UserId == userId);
        if (pet == null)
            return NotFound();
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    public IActionResult Details(int id)
    {
        var pet = _context.Pets.Find(id);
        if (pet == null)
            return NotFound();
        return View(pet);
    }


    public IActionResult Create()
    {
        return View(new CreatePetViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name, CreatePetViewModel vm)
    // public async Task<IActionResult> Create(Pet pet)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogError("[PetController] Pet name must be between 3 and 20 letters");
            return View(vm);
        }

        const int userId = 3;
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            _logger.LogError("[PetController] User not found");
            return NotFound();
            
        }

        Pet pet = new Pet
        {
            Name = name,
            Weight = 5,
            IconUrl = "/images/pet-picture.png",
            UserId = userId
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Pet created!");
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    [HttpGet]

    public IActionResult Edit(int id)
    {
        var pet = _context.Pets.Find(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }
        return View(pet);
    }

    [HttpPost]
    public IActionResult Edit(int id, string name)
    {


        var petEntity = _context.Pets.Find(id);
        if (petEntity == null)
        {
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(petEntity);
        }

        petEntity.Name = name;
        _context.SaveChanges();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var pet = _context.Pets.Find(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found");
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
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }

        _context.Pets.Remove(pet);
        _context.SaveChanges();

        return RedirectToAction("Create", "Pet");
    }
}
