using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Chain {
    public sealed class FallbackHandler : UIEventHandlerBase {
        protected override bool TryHandle(UIEvent @event) {
            ApplicationTelemetrySingleton.Instance.LogOperation("Chain", "Fallback", TimeSpan.Zero, @event.EventType);
            return true;
        }
    }
}
