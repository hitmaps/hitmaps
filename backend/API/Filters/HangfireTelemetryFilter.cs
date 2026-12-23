using System.Diagnostics;
using Hangfire.Server;

namespace API.Filters;

public class HangfireTelemetryFilter : IServerFilter
{
    public const string ActivitySourceName = "Hitmaps.Hangfire";

    private static readonly ActivitySource Source = new(ActivitySourceName);

    public void OnPerforming(PerformingContext context)
    {
        var job = context.BackgroundJob.Job;
        var activity = Source.StartActivity($"{job.Type.Name}.{job.Method.Name}", ActivityKind.Internal);
        if (activity is null)
            return;

        activity.SetTag("hangfire.job.id", context.BackgroundJob.Id);
        context.Items["signoz.activity"] = activity;
    }

    public void OnPerformed(PerformedContext context)
    {
        // Hangfire's dictionary throws when the key is missing. With SigNoz
        // off, no activity is stored, so a lookup must not throw.
        if (!context.Items.TryGetValue("signoz.activity", out var stored) || stored is not Activity activity)
            return;

        if (context.Exception is not null)
        {
            activity.SetStatus(ActivityStatusCode.Error, context.Exception.Message);
            activity.AddException(context.Exception);
        }

        activity.Dispose();
    }
}
