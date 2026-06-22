using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Theme {
    public abstract class ThemeFactoryBase(
        string themeName,
        FlyweightFactory flyweightFactory,
        StyleKey defaultStyleKey)
        : IThemeFactory {
        protected readonly FlyweightFactory FlyweightFactory = flyweightFactory;

        public string ThemeName { get; } = themeName;

        public ThemeConfiguration Configuration => new(ThemeName, defaultStyleKey);

        public IButton CreateButton() {
            ApplicationTelemetrySingleton.Instance.LogOperation("AbstractFactory", "CreateButton", TimeSpan.Zero, ThemeName);
            return new ButtonComponent($"{ThemeName}-button", "Button", new Rectangle(0, 0, 120, 32), Style, CreateRenderingStrategy());
        }

        public ICheckBox CreateCheckBox() {
            ApplicationTelemetrySingleton.Instance.LogOperation("AbstractFactory", "CreateCheckBox", TimeSpan.Zero, ThemeName);
            return new CheckBoxComponent($"{ThemeName}-checkbox", "CheckBox", new Rectangle(0, 0, 160, 28), Style, CreateRenderingStrategy());
        }

        public IDialogRenderer CreateDialogRenderer() =>
            new DialogComponent($"{ThemeName}-renderer", "Renderer", new Rectangle(0, 0, 400, 240), Style, CreateRenderingStrategy());

        public IFontEngine CreateFontEngine() => new FontEngine(Style.Font);

        public IRenderingStrategy CreateRenderingStrategy() => new RecordingRenderingStrategy(ThemeName);

        protected IUIStyleFlyweight Style => FlyweightFactory.GetFlyweight(defaultStyleKey);
    }
}
