using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Observer {
    public interface IUIStateObserver : IDisposable {
        void OnStateChange(IUIComponent component, UIStateChangeData data);

        void OnError(IUIComponent component, Exception error);
    }
}
