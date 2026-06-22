using CrossPlatformUISimulator.Events;

namespace CrossPlatformUISimulator.Chain {
    public abstract class UIEventHandlerBase : IUIEventHandler {
        private IUIEventHandler? _next;

        public IUIEventHandler SetNext(IUIEventHandler next) {
            _next = next;
            return this;
        }

        public bool Handle(UIEvent @event) => TryHandle(@event) || (_next?.Handle(@event) ?? false);

        protected abstract bool TryHandle(UIEvent @event);
    }
}
