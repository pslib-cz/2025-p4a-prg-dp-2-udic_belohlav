namespace Dp2LoggingAdapter.Analytics;

public sealed class ThirdPartyAnalyticsTracker : IAnalyticsTracker
{
    private readonly ThirdPartyAnalyticsLibrary _library;

    public ThirdPartyAnalyticsTracker(ThirdPartyAnalyticsLibrary library)
    {
        _library = library ?? throw new ArgumentNullException(nameof(library));
    }

    public void TrackEvent(string eventName, int severity)
    {
        _library.TrackEvent(eventName, severity);
    }
}
