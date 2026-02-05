# DP2 - ILogger Adapter

Console app demonstrating an adapter from `ILogger.Log(string)` to a third-party analytics API `TrackEvent(string, int)`.

## Run

```bash
dotnet run --project src/Dp2LoggingAdapter
```

## Tests

```bash
dotnet test
```

## Library Decision
The adapter and domain logic are small and project-specific, so no external libraries are used for logging/adapter behavior. Unit tests use xUnit.
