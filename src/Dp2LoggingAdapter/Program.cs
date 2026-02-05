using Dp2LoggingAdapter.Analytics;
using Dp2LoggingAdapter.Logging;

var analyticsLibrary = new ThirdPartyAnalyticsLibrary();
var tracker = new ThirdPartyAnalyticsTracker(analyticsLibrary);
ILogger logger = new AnalyticsLoggerAdapter(tracker);

logger.Log("Hero entered the forest");
logger.Log("  ");
