using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Proxy {
    public interface ILazyComponentProxy : IUIComponent {
        bool IsMaterialized { get; }

        void Materialize();

        IUIComponent GetRealSubject();
    }
}
