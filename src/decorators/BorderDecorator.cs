using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Decorators {
    public sealed class BorderDecorator(IUIComponent inner) : DecoratorComponent(inner) {
        public override void Render(IRenderingContext context) {
            context.Record($"decorator:border:{Id}");
            base.Render(context);
        }

        public override IUIComponent Clone() => new BorderDecorator(Inner.Clone());
    }
}
