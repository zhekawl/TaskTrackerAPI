using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Services;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = [];

    public IEnumerable<BaseTask> GetAll() => _tasks.AsReadOnly();

    public BaseTask? GetById(Guid id) =>
        _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(BaseTask task) => _tasks.Add(task);
}
