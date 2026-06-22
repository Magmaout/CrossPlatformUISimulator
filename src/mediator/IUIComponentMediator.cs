using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Mediator {
    public interface IUIComponentMediator {
        void Register(IUIComponent component);

        void Unregister(IUIComponent component);

        void Subscribe(IUIComponent component, Subscription subscription);

        void Notify(IUIComponent sender, UIEvent @event);
    }
}
