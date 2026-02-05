using Dp2LoggingAdapter.Analytics;

namespace Dp2LoggingAdapter.Logging;

public sealed class AnalyticsLoggerAdapter : ILogger
{
    public const int DefaultSeverity = 1;

    private readonly IAnalyticsTracker _tracker;

    public AnalyticsLoggerAdapter(IAnalyticsTracker tracker)
    {
        _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
    }

    public void Log(string message)
    {
        var eventName = NormalizeEventName(message);
        _tracker.TrackEvent(eventName, DefaultSeverity);
    }

    private static string NormalizeEventName(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return "UnknownEvent";
        }

        return message.Trim();
    }
}
