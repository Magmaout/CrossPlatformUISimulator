using System.Collections.Concurrent;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Mediator {
    public sealed class EventDrivenMediator(IEventRouter router) : IUIComponentMediator {
        private readonly ConcurrentDictionary<string, WeakReference<IUIComponent>> _components = new();
        private readonly ConcurrentDictionary<string, List<Subscription>> _subscriptions = new();

        public void Register(IUIComponent component) =>
            _components[component.Id] = new WeakReference<IUIComponent>(component);

        public void Unregister(IUIComponent component) {
            _components.TryRemove(component.Id, out _);
            _subscriptions.TryRemove(component.Id, out _);
        }

        public void Subscribe(IUIComponent component, Subscription subscription) {
            Register(component);
            _subscriptions.AddOrUpdate(
                component.Id,
                _ => [subscription],
                (_, existing) => [.. existing, subscription]);
        }

        public void Notify(IUIComponent sender, UIEvent @event) {
            List<(IUIComponent Component, Subscription Subscription)> all = [];
            foreach ((string id, List<Subscription> list) in _subscriptions) {
                if (_components.TryGetValue(id, out WeakReference<IUIComponent>? reference) && reference.TryGetTarget(out IUIComponent? component)) {
                    all.AddRange(list.Select(subscription => (component, subscription)));
                }
            }

            int delivered = 0;
            foreach ((IUIComponent component, Subscription subscription) in router.Route(@event, all)) {
                subscription.Handler(component, @event);
                delivered++;
            }

            ApplicationTelemetrySingleton.Instance.LogOperation("Mediator", "Delivered", TimeSpan.Zero, delivered.ToString());
        }
    }
}
