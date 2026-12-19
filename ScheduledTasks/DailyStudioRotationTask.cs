using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;

namespace StudioCollections;

// Native scheduled task: every execution intentionally generates a new snapshot.
// No startup trigger; Current() preserves the saved generation across restarts.
public sealed class DailyStudioRotationTask(ILogger<DailyStudioRotationTask> logger) : IScheduledTask
{
    public string Name => "Rotation quotidienne des studios";
    public string Key => "StudioCollectionsDailyRotation";
    public string Description => "Régénère l'ordre aléatoire et les dégradés des cartes studios à chaque exécution.";
    public string Category => "Studio Collections";

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
    {
        yield return new TaskTriggerInfo
        {
            Type = TaskTriggerInfoType.DailyTrigger,
            TimeOfDayTicks = TimeSpan.FromMinutes(1).Ticks
        };
    }

    public Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = DailyStudioRotation.Current(force: true, logger: logger);
        logger.LogInformation("Studio Collections daily rotation {Revision} ready for {Day}", snapshot.Revision, snapshot.Day);
        progress.Report(100);
        return Task.CompletedTask;
    }
}
