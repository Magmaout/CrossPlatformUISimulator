using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class SliderComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : LeafComponentBase(id, text, boundingBox, style, renderingStrategy) {
        public int Value { get; private set; }

        public void SetValue(int value) => Value = Math.Clamp(value, 0, 100);

        public override IUIComponent Clone() {
            SliderComponent clone = new(Id, Text, BoundingBox, Style, RenderingStrategy);
            clone.SetValue(Value);
            return clone;
        }

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
