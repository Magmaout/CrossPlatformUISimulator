using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Chain {
    public interface IUIEventHandler {
        IUIEventHandler SetNext(IUIEventHandler next);

        bool Handle(UIEvent @event);
    }
}
