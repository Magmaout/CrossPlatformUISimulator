using CrossPlatformUISimulator.Flyweight;

namespace CrossPlatformUISimulator.Theme {
    public sealed class CupertinoThemeFactory(FlyweightFactory flyweightFactory)
        : ThemeFactoryBase("Cupertino", flyweightFactory, new StyleKey("Cupertino", "Default", "SF Pro", 14));
}
