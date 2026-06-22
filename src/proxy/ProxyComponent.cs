using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Proxy {
    public sealed class ProxyComponent : ILazyComponentProxy {
        private readonly Lazy<IUIComponent> _lazy;
        private readonly WidgetConfig _config;
        private StyleKey _styleKey;

        public ProxyComponent(IWidgetFactory factory, WidgetConfig config) {
            _config = config;
            _styleKey = config.StyleKey;
            _lazy = new Lazy<IUIComponent>(() => factory.CreateWidget(_config with { StyleKey = _styleKey }), LazyThreadSafetyMode.ExecutionAndPublication);
        }

        // Конструктор для обратной совместимости с тестами
        public ProxyComponent(IUIComponent innerComponent) {
            _lazy = new Lazy<IUIComponent>(() => innerComponent, LazyThreadSafetyMode.ExecutionAndPublication);
            _config = new WidgetConfig {
                Type = WidgetType.Button,
                Id = innerComponent.Id,
                Text = innerComponent.Text,
                Bounds = innerComponent.BoundingBox,
                StyleKey = new StyleKey("Fluent", "Default", "Segoe UI", 14)
            };
            _styleKey = _config.StyleKey;
        }

        public string Id => _config.Id;

        public string Text => IsMaterialized ? _lazy.Value.Text : _config.Text;

        public bool Visible => true;

        public bool Enabled => true;

        public Rectangle BoundingBox => IsMaterialized ? _lazy.Value.BoundingBox : _config.Bounds;

        public IUIStyleFlyweight Style => GetRealSubject().Style;

        public string StateName => IsMaterialized ? _lazy.Value.StateName : "Unmaterialized";

        public bool IsMaterialized => _lazy.IsValueCreated;

        public void Materialize() {
            _ = _lazy.Value;
        }

        public void EnsureMaterialized() => Materialize();

        public IUIComponent GetRealSubject() => _lazy.Value;

        public void Render(IRenderingContext context) => GetRealSubject().Render(context);

        public void SetPosition(Point position) => GetRealSubject().SetPosition(position);

        public void SetText(string text) => GetRealSubject().SetText(text);

        public void SetStyle(IUIStyleFlyweight style) {
            _styleKey = new StyleKey(style.Font.Family, "ProxyUpdated", style.Font.Family, style.Font.Size);
            if (IsMaterialized) {
                _lazy.Value.SetStyle(style);
            }
        }

        public void SwitchRenderingStrategy(IRenderingStrategy newStrategy) => GetRealSubject().SwitchRenderingStrategy(newStrategy);

        public void TransitionTo(IComponentState newState) => GetRealSubject().TransitionTo(newState);

        public void HandleClick() => GetRealSubject().HandleClick();

        public T? FindById<T>(string id) where T : class, IUIComponent {
            if (Id == id && this is T proxy) {
                return proxy;
            }

            return IsMaterialized ? GetRealSubject().FindById<T>(id) : null;
        }

        public IUIComponent Clone() => new ProxyComponent(new FixedComponentFactory(_config.StyleKey.Theme, GetRealSubject().Clone()), _config);

        public IMemento CreateMemento() => IsMaterialized ? GetRealSubject().CreateMemento() : new ProxySnapshot(Id, _config);

        public void Restore(IMemento memento) {
            if (IsMaterialized) {
                GetRealSubject().Restore(memento);
            }
        }

        public void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);

        public void Dispose() {
            if (IsMaterialized) {
                GetRealSubject().Dispose();
            }
        }

        private sealed record ProxySnapshot(string Id, WidgetConfig Config) : IMemento;

        private sealed class FixedComponentFactory(string expectedTheme, IUIComponent component) : IWidgetFactory {
            public string ExpectedTheme { get; } = expectedTheme;

            public IUIComponent CreateWidget(WidgetConfig config) => component.Clone();
        }
    }
}
