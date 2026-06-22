using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Strategy {
    public sealed class StackLayoutStrategy(bool vertical = true) : ILayoutStrategy {
        public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(IContainerComponent container, LayoutContext context) {
            Dictionary<IUIComponent, Rectangle> result = [];
            int cursor = context.PaddingY;
            foreach (IUIComponent child in container.Children) {
                Rectangle current = vertical
                    ? new Rectangle(context.PaddingX, cursor, 200, child.BoundingBox.Height)
                    : new Rectangle(cursor, context.PaddingY, child.BoundingBox.Width, 100);
                result[child] = current;
                cursor += (vertical ? current.Height : current.Width) + context.Spacing;
            }

            return result;
        }
    }
}
