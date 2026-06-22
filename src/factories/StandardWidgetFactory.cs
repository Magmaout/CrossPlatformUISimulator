using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Factories {
    public sealed class StandardWidgetFactory(string expectedTheme, FlyweightFactory flyweightFactory, Func<IRenderingStrategy> strategyFactory)
        : RegistryWidgetFactory(expectedTheme, flyweightFactory, strategyFactory);
}
