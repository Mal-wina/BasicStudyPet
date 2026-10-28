using BasicStudyPet.Data;
using BasicStudyPet.Models;
using BasicStudyPet.Services;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;



public class PetController : Controller
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<PetController> _logger;
    private readonly QuestService _questservice;

    public PetController(StudyPetDbContext context, QuestService questService, ILogger<PetController> logger)
    {
        _context = context;
        _logger = logger;
        _questservice = questService;
    }

    public IActionResult Index()
    {
        const int userId = 3; // for basic project only
        var pet = _context.Pets.FirstOrDefault(p => p.UserId == userId);
        if (pet == null)
            return RedirectToAction("Create");
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    public IActionResult Details(int id)
    {
        var pet = _context.Pets.Find(id);
        if (pet == null)
        {
            return RedirectToAction("Create");
        }
        return View(pet);
    }


    public IActionResult Create()
    {
        return View(new CreatePetViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePetViewModel vm)
    // public async Task<IActionResult> Create(Pet pet)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogError("[PetController] Pet name must be between 3 and 20 letters");
            return View(vm);
        }

        const int userId = 3; // for basic project only
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            _logger.LogError("[PetController] User not found");
            return NotFound();

        }

        Pet pet = new Pet
        {
            Name = vm.Name,
            PetType = vm.Type!.Value,
            WeightGrams = 5, //satrting weight for each pet
            //IconUrl = $"/images/{vm.Type}.png",
            UserId = userId,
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

    [HttpPost]
    public async Task<IActionResult> FeedPet(int petId)
    {  
        var userId = 4; //temporary
        var pet = _context.Pets.Find(petId);
        if (pet == null)
            return NotFound();

        var user = _context.Users.Find(pet.UserId);
        if (user == null)
            return NotFound();

        if (user.Wallet < 10)
        {
            TempData["FeedError"] = "You don't have enough money.";
            return RedirectToAction("Index", "Home"); //satying on home page
        }

        user.Wallet -= 10;
        pet.WeightGrams += 100;

        await _questservice.RecordProgress(userId, Enums.QuestType.FeedCount, 1);

        _context.SaveChanges();

        return RedirectToAction("Index", "Home"); //satying on home page
    }

}
