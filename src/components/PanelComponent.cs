using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class PanelComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : ContainerComponentBase(id, text, boundingBox, style, renderingStrategy) {
        public override IUIComponent Clone() {
            PanelComponent clone = new(Id, Text, BoundingBox, Style, RenderingStrategy);
            CopyChildrenTo(clone);
            return clone;
        }

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
