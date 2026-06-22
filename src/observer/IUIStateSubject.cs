namespace CrossPlatformUISimulator.Observer {
    public interface IUIStateSubject {
        void Attach(IUIStateObserver observer);

        void Detach(IUIStateObserver observer);

        void Notify(UIStateChangeData data);
    }
}
