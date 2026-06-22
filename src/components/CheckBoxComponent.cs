using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class CheckBoxComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : LeafComponentBase(id, text, boundingBox, style, renderingStrategy), ICheckBox {
        public bool IsChecked { get; private set; }

        public void Toggle() => IsChecked = !IsChecked;

        public override IUIComponent Clone() {
            CheckBoxComponent clone = new(Id, Text, BoundingBox, Style, RenderingStrategy);
            if (IsChecked) {
                clone.Toggle();
            }

            return clone;
        }

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
