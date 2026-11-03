using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using BasicStudyPet.Services;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;


[Authorize]
public class PetController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<PetController> _logger;
    private readonly UserManager<User> _userManager;

    private readonly IPetRepository _petRepository;
    private readonly QuestService _questservice;

    public PetController(IUserRepository userRepository, UserManager<User> userManager, QuestService questService, ILogger<PetController> logger, IPetRepository petRepository)
    {
        _userRepository = userRepository;
        _logger = logger;
        _userManager = userManager;
        _petRepository = petRepository;
        _questservice = questService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var pet = await _petRepository.GetPetByUserIdAsync(userId);
        if (pet == null)
            return RedirectToAction("Create");
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            return RedirectToAction("Create");
        }
        if (_userManager.GetUserId(User) != pet.UserId)
        {
            return Forbid();
        }
        return View(pet);
    }


    public IActionResult Create()
    {
        return View(new CreatePetViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePetViewModel vm)
    // public async Task<IActionResult> Create(Pet pet)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogError("[PetController] Pet name must be between 3 and 20 letters");
            return View(vm);
        }

        var userId = _userManager.GetUserId(User)!;
        var user = await _userRepository.GetUserByIdAsync(userId);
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

        bool created = await _petRepository.CreateAsync(pet);
        if (!created)
        {
            _logger.LogWarning("[PetController] Pet creation failed for user {userId}", userId);
            return View(vm);
        }
        _logger.LogInformation("[PetController] Pet created!");
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    [HttpGet]

    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }

        if (_userManager.GetUserId(User) != pet.UserId)
        {
            return Forbid();
        }
        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name)
    {

        var petEntity = await _petRepository.GetPetByIdAsync(id);
        if (petEntity == null)
        {
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }

        if (_userManager.GetUserId(User) != petEntity.UserId)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(petEntity);
        }

        petEntity.Name = name;

        if (!await _petRepository.UpdateAsync(petEntity))
        {
            return View(petEntity);

        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found");
            return NotFound();
        }

        if (_userManager.GetUserId(User) != pet.UserId)
        {
            return Forbid();
        }

        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);

        if (pet == null)
        {
            return NotFound();
        }

        if (pet.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (!await _petRepository.DeleteAsync(id))
        {
            return NotFound();
        }

        return RedirectToAction("Create", "Pet");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FeedPet(int petId)
    {  
        var userId = _userManager.GetUserId(User)!;
        var pet = await _petRepository.GetPetByIdAsync(petId);
        if (pet == null)
        {
            return NotFound();
        }

        if (pet.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        var result = await _petRepository.FeedPetAsync(petId, 10, 100); //100 gram increases for 10 coins

        switch (result)
        {
            case FeedPetResult.PetNotFound:
                return NotFound();
            case FeedPetResult.NotEnoughMoney:
                TempData["FeedError"] = "You don't have enough money";
                break;
            case FeedPetResult.Failed:
                TempData["FeedError"] = "Something went wrong. Please try again";
                break;
            case FeedPetResult.Success:
                await _questservice.RecordProgress(userId, QuestType.FeedCount, 1);
                await _questservice.RecordProgress(userId, QuestType.CoinsSpent, 10);
                break;
        }
    
        return RedirectToAction("Index", "Home"); //satying on home page
    }

}
