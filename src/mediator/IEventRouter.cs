using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Mediator {
    public interface IEventRouter {
        IEnumerable<(IUIComponent Component, Subscription Subscription)> Route(
            UIEvent @event,
            IEnumerable<(IUIComponent Component, Subscription Subscription)> subscriptions);
    }
}
