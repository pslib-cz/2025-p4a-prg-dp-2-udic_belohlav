namespace Dp2LoggingAdapter.Analytics;

public interface IAnalyticsTracker
{
    void TrackEvent(string eventName, int severity);
}
