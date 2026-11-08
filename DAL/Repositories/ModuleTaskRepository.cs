
using BasicStudyPet.DAL;
using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class ModuleTaskRepository : IModuleTaskRepository
{

    private readonly StudyPetDbContext _db;
    private readonly ILogger<ModuleTaskRepository> _logger;

    public ModuleTaskRepository(StudyPetDbContext db, ILogger<ModuleTaskRepository> logger)
    {
        _logger = logger;
        _db = db;
    }


    public async Task<ModuleTask?> GetTaskByIdAsync(int id)
    {
        try
        {
            return await _db.ModuleTasks.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask FindAsync(id) failed when GetModuleTaskByIdAsync for ModuleTaskId {ModuleTaskId:0000}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<TaskOption?> GetOptionWithTaskAsync(int taskId, int optionId)
    {
        try
        {
            var option = await _db.TaskOptions
            .Include(o => o.ModuleTask)
            .FirstOrDefaultAsync(o => o.Id == optionId && o.ModuleTaskId == taskId);

            return option;

        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask GetOptionWithTaskAsync failed for ModuleTaskId {ModuleTaskId:0000}, OptionId {OptionId:0000}, error message: {e}", taskId, optionId, e.Message);
            return null;
        }
    }


}