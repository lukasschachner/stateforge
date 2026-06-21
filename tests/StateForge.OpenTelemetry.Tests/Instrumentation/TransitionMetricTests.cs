using StateForge.OpenTelemetry;

namespace StateForge.OpenTelemetry.Tests.Instrumentation;

public class TransitionMetricTests
{
    [Fact]
    public async Task FinalOutcomeRecordsAttemptAndDurationMetrics()
    {
        using var metrics = new MetricCapture();
        using var observer = new StateMachineTelemetryObserver<TelemetryState, TelemetryEvent>();

        await TelemetryTestDomain.Create().ApplyAsync(TelemetryState.Draft, new Submit(), observer: observer);
        metrics.Dispose();

        Assert.Contains(metrics.Measurements,
            m => string.Equals(m.InstrumentName, StateMachineTelemetryNames.TransitionAttemptsInstrumentName, StringComparison.Ordinal) && m.Value == 1);
        Assert.Contains(metrics.Measurements,
            m => string.Equals(m.InstrumentName, StateMachineTelemetryNames.TransitionDurationInstrumentName, StringComparison.Ordinal) && m.Value >= 0);
        var attempt = metrics.Measurements.First(m => string.Equals(m.InstrumentName, StateMachineTelemetryNames.TransitionAttemptsInstrumentName, StringComparison.Ordinal));
        Assert.Equal("Success", attempt.Tags[StateMachineTelemetryNames.OutcomeAttribute]);
    }
}