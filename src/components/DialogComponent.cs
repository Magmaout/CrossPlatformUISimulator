using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public sealed class DialogComponent(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : ContainerComponentBase(id, text, boundingBox, style, renderingStrategy), IDialog, IDialogRenderer {
        public void Show(IContainerComponent dialog, IRenderingContext context) => dialog.Render(context);

        public override IUIComponent Clone() {
            DialogComponent clone = new(Id, Text, BoundingBox, Style, RenderingStrategy);
            CopyChildrenTo(clone);
            return clone;
        }

        public override void Accept(IUIComponentVisitor visitor) => visitor.Visit(this);
    }
}
