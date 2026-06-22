using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Chain {
    public sealed class RoutingHandler(IContainerComponent root) : UIEventHandlerBase {
        protected override bool TryHandle(UIEvent @event) {
            IUIComponent? component = root.FindById<IUIComponent>(@event.TargetComponentId);
            if (component is null) {
                return false;
            }

            ApplicationTelemetrySingleton.Instance.LogOperation("Chain", "Routed", TimeSpan.Zero, component.Id);
            return false;
        }
    }
}
