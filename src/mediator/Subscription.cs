using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Mediator {
    public sealed record Subscription(Predicate<UIEvent> Filter, Action<IUIComponent, UIEvent> Handler);
}
