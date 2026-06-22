using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Factories {
    public abstract class RegistryWidgetFactory : IWidgetFactory {
        private readonly Dictionary<WidgetType, Func<WidgetConfig, IUIComponent>> _creators = [];
        private readonly FlyweightFactory _flyweightFactory;
        private readonly Func<IRenderingStrategy> _strategyFactory;

        protected RegistryWidgetFactory(string expectedTheme, FlyweightFactory flyweightFactory, Func<IRenderingStrategy> strategyFactory) {
            ExpectedTheme = expectedTheme;
            _flyweightFactory = flyweightFactory;
            _strategyFactory = strategyFactory;
            RegisterDefaults();
        }

        public string ExpectedTheme { get; }

        public IUIComponent CreateWidget(WidgetConfig config) {
            ArgumentNullException.ThrowIfNull(config);
            if (!config.StyleKey.Theme.Equals(ExpectedTheme, StringComparison.OrdinalIgnoreCase)) {
                throw new InvalidOperationException($"Widget factory expects theme '{ExpectedTheme}', but got '{config.StyleKey.Theme}'.");
            }

            if (!_creators.TryGetValue(config.Type, out Func<WidgetConfig, IUIComponent>? creator)) {
                throw new InvalidOperationException($"Widget type '{config.Type}' is not registered.");
            }

            ApplicationTelemetrySingleton.Instance.LogOperation("FactoryMethod", "CreateWidget", TimeSpan.Zero, config.Type.ToString());
            return Decorate(creator(config));
        }

        public void Register(WidgetType type, Func<WidgetConfig, IUIComponent> creator) {
            ArgumentNullException.ThrowIfNull(creator);
            _creators[type] = creator;
        }

        protected virtual IUIComponent Decorate(IUIComponent component) => component;

        private void RegisterDefaults() {
            Register(WidgetType.Button, config => new ButtonComponent(config.Id, config.Text, config.Bounds, Style(config), _strategyFactory()));
            Register(WidgetType.TextBox, config => new TextBoxComponent(config.Id, config.Text, config.Bounds, Style(config), _strategyFactory()));
            Register(WidgetType.Panel, config => new PanelComponent(config.Id, config.Text, config.Bounds, Style(config), _strategyFactory()));
            Register(WidgetType.CheckBox, config => new CheckBoxComponent(config.Id, config.Text, config.Bounds, Style(config), _strategyFactory()));
            Register(WidgetType.Slider, config => new SliderComponent(config.Id, config.Text, config.Bounds, Style(config), _strategyFactory()));
            Register(WidgetType.LegacyRenderer, config => new PanelComponent(config.Id, config.Text, config.Bounds, Style(config), new LegacyEngineRenderingAdapter(new LegacyGraphicsEngine())));
        }

        private IUIStyleFlyweight Style(WidgetConfig config) => _flyweightFactory.GetFlyweight(config.StyleKey);
    }
}
