using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Mediator {
    public sealed class PredicateEventRouter : IEventRouter {
        public IEnumerable<(IUIComponent Component, Subscription Subscription)> Route(
            UIEvent @event,
            IEnumerable<(IUIComponent Component, Subscription Subscription)> subscriptions) =>
            subscriptions.Where(item => item.Subscription.Filter(@event));
    }
}
