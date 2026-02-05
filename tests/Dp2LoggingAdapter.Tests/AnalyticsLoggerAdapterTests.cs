using Dp2LoggingAdapter.Analytics;
using Dp2LoggingAdapter.Logging;

namespace Dp2LoggingAdapter.Tests;

public sealed class AnalyticsLoggerAdapterTests
{
    [Fact]
    public void Log_Forwards_Message_With_Default_Severity()
    {
        var tracker = new RecordingTracker();
        var adapter = new AnalyticsLoggerAdapter(tracker);

        adapter.Log("UserSignedIn");

        Assert.Equal("UserSignedIn", tracker.LastEventName);
        Assert.Equal(AnalyticsLoggerAdapter.DefaultSeverity, tracker.LastSeverity);
    }

    [Fact]
    public void Log_Normalizes_Whitespace_Message()
    {
        var tracker = new RecordingTracker();
        var adapter = new AnalyticsLoggerAdapter(tracker);

        adapter.Log("   ");

        Assert.Equal("UnknownEvent", tracker.LastEventName);
        Assert.Equal(AnalyticsLoggerAdapter.DefaultSeverity, tracker.LastSeverity);
    }

    [Fact]
    public void Log_Propagates_Tracker_Exception()
    {
        var adapter = new AnalyticsLoggerAdapter(new ThrowingTracker());

        Assert.Throws<InvalidOperationException>(() => adapter.Log("Failure"));
    }

    private sealed class RecordingTracker : IAnalyticsTracker
    {
        public string? LastEventName { get; private set; }
        public int LastSeverity { get; private set; }

        public void TrackEvent(string eventName, int severity)
        {
            LastEventName = eventName;
            LastSeverity = severity;
        }
    }

    private sealed class ThrowingTracker : IAnalyticsTracker
    {
        public void TrackEvent(string eventName, int severity)
        {
            throw new InvalidOperationException("Simulated tracker failure.");
        }
    }
}
