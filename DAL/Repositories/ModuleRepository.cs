using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class ModuleRepository : IModuleRepository
{
    private readonly StudyPetDbContext _db;
    private readonly ILogger<ModuleRepository> _logger;

    public ModuleRepository(StudyPetDbContext db, ILogger<ModuleRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int?> CountAsync()
    {
        try
        {
            return await _db.Modules.CountAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleRepository] Module CountAsync() failed, error message: {e}", e.Message);
            return null;
        }
    }
}
