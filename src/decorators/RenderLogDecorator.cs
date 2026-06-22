using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Decorators {
    public sealed class RenderLogDecorator(IUIComponent inner) : DecoratorComponent(inner) {
        public override void Render(IRenderingContext context) {
            ApplicationTelemetrySingleton.Instance.LogOperation("Decorator", "Render", TimeSpan.Zero, Id);
            base.Render(context);
        }

        public override IUIComponent Clone() => new RenderLogDecorator(Inner.Clone());
    }
}
