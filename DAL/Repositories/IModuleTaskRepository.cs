
using BasicStudyPet.Models;

namespace BasicStudyPet.DAL.Repositories;

public interface IModuleTaskRepository
{
    public Task<ModuleTask?> GetTaskByIdAsync(int id);

    public Task<TaskOption?> GetOptionWithTaskAsync(int taskId, int optionId);

}