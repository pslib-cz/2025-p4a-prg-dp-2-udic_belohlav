namespace Dp2LoggingAdapter.Analytics;

public sealed class ThirdPartyAnalyticsLibrary
{
    public void TrackEvent(string eventName, int severity)
    {
        Console.WriteLine($"[Analytics] Event: {eventName}, Severity: {severity}");
    }
}
