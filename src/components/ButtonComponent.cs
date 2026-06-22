using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class ButtonComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : LeafComponentBase(id, text, boundingBox, style, renderingStrategy), IButton {
        public override IUIComponent Clone() => new ButtonComponent(Id, Text, BoundingBox, Style, RenderingStrategy);

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
