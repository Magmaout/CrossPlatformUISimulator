using System.Collections.Concurrent;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Chain {
    public sealed class ThrottlingHandler(TimeSpan interval) : UIEventHandlerBase {
        private readonly ConcurrentDictionary<string, long> _lastTicks = new();

        protected override bool TryHandle(UIEvent @event) {
        long current = @event.Timestamp.Ticks;
        long previous = _lastTicks.GetOrAdd(@event.TargetComponentId, current);
        if (current - previous < interval.Ticks && previous != current) {
            ApplicationTelemetrySingleton.Instance.LogOperation("Chain", "Throttled", TimeSpan.Zero, @event.TargetComponentId);
            // Событие отброшено (throttled), не обрабатываем его
            return false;
        }

        _lastTicks[@event.TargetComponentId] = current;
        // Событие прошло throttling, но не обработано этим handler
        return false;
    }
    }
}
