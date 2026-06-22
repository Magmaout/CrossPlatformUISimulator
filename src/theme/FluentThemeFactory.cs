using CrossPlatformUISimulator.Flyweight;

namespace CrossPlatformUISimulator.Theme {
    public sealed class FluentThemeFactory(FlyweightFactory flyweightFactory)
        : ThemeFactoryBase("Fluent", flyweightFactory, new StyleKey("Fluent", "Default", "Segoe UI", 14));
}
