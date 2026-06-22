using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Proxy {
    public sealed class ProtectionProxy(IUIComponent inner, bool hasPermission = true) : IUIComponent {
        private bool _locked;
        private readonly bool _hasPermission = hasPermission;

        public string Id => inner.Id;
        public string Text => inner.Text;
        public bool Visible => inner.Visible;
        public bool Enabled => inner.Enabled;
        public Rectangle BoundingBox => inner.BoundingBox;
        public IUIStyleFlyweight Style => inner.Style;
        public string StateName => inner.StateName;
        public bool IsLocked => _locked;

        public void LockComponent() => _locked = true;

        public void Render(IRenderingContext context) => inner.Render(context);

        public void SetPosition(Point position) {
            EnsurePermission();
            inner.SetPosition(position);
        }

        public void SetText(string text) {
            EnsurePermission();
            inner.SetText(text);
        }

        public void SetStyle(IUIStyleFlyweight style) {
            EnsurePermission();
            inner.SetStyle(style);
        }

        public void SwitchRenderingStrategy(IRenderingStrategy newStrategy) => inner.SwitchRenderingStrategy(newStrategy);

        public void TransitionTo(IComponentState newState) {
            EnsurePermission();
            inner.TransitionTo(newState);
        }

        public void HandleClick() => inner.HandleClick();

        public T? FindById<T>(string id) where T : class, IUIComponent => inner.FindById<T>(id);

        public IUIComponent Clone() => new ProtectionProxy(inner.Clone(), _hasPermission);

        public IMemento CreateMemento() => inner.CreateMemento();

        public void Restore(IMemento memento) {
            EnsurePermission();
            inner.Restore(memento);
        }

        public void Accept(IUIComponentVisitor visitor) => inner.Accept(visitor);

        public void Dispose() => inner.Dispose();

        private void EnsurePermission() {
            if (!_hasPermission) {
                throw new UnauthorizedAccessException($"Access denied to component '{Id}'.");
            }
        }
    }
}
