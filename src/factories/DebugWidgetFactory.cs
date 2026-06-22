using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Factories {
    public sealed class DebugWidgetFactory(string expectedTheme, FlyweightFactory flyweightFactory, Func<IRenderingStrategy> strategyFactory)
        : RegistryWidgetFactory(expectedTheme, flyweightFactory, strategyFactory) {
        protected override IUIComponent Decorate(IUIComponent component) =>
            new RenderLogDecorator(new BorderDecorator(component));
    }
}
