using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Chain {
    public sealed class ValidationHandler : UIEventHandlerBase {
        protected override bool TryHandle(UIEvent @event) {
            if (string.IsNullOrWhiteSpace(@event.TargetComponentId)) {
                throw new InvalidOperationException("Target component id is required.");
            }

            return false;
        }
    }
}
