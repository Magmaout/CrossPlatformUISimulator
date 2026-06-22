using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class TextBoxComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : LeafComponentBase(id, text, boundingBox, style, renderingStrategy) {
        public override IUIComponent Clone() => new TextBoxComponent(Id, Text, BoundingBox, Style, RenderingStrategy);

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
