using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Observer {
    public sealed class SafeObserverSubject(IUIComponent owner) : IUIStateSubject, IDisposable {
        private readonly object _gate = new();
        private IUIStateObserver[] _observers = [];
        private bool _disposed;

        public void Attach(IUIStateObserver observer) {
            ArgumentNullException.ThrowIfNull(observer);
            lock (_gate) {
                ObjectDisposedException.ThrowIf(_disposed, this);
                _observers = [.. _observers, observer];
            }
        }

        public void Detach(IUIStateObserver observer) {
            lock (_gate) {
                _observers = [.. _observers.Where(current => !ReferenceEquals(current, observer))];
            }
        }

        public void Notify(UIStateChangeData data) {
            IUIStateObserver[] snapshot = Volatile.Read(ref _observers);
            foreach (IUIStateObserver observer in snapshot) {
                try {
                    observer.OnStateChange(owner, data);
                } catch (Exception error) {
                    observer.OnError(owner, error);
                }
            }
        }

        public void Dispose() {
            lock (_gate) {
                if (_disposed) {
                    return;
                }

                _disposed = true;
                foreach (IUIStateObserver observer in _observers) {
                    observer.Dispose();
                }

                _observers = [];
            }
        }
    }
}
