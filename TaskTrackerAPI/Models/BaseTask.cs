using System.Text.Json.Serialization;

namespace TaskTrackerAPI.Models;

public delegate void TaskCompletedHandler(BaseTask task);

[JsonDerivedType(typeof(BugReportTask), typeDiscriminator: "bug")]
[JsonDerivedType(typeof(FeatureRequestTask), typeDiscriminator: "feature")]

public abstract class BaseTask
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public bool IsCompleted { get; private set; }

    public event TaskCompletedHandler? OnTaskCompleted;

    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this);
        }
    }
}
