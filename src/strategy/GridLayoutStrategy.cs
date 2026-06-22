using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Strategy {
    public sealed class GridLayoutStrategy(int columns) : ILayoutStrategy {
        public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(IContainerComponent container, LayoutContext context) {
            int safeColumns = Math.Max(1, columns);
            int width = Math.Max(1, (400 - context.PaddingX * 2) / safeColumns);
            Dictionary<IUIComponent, Rectangle> result = [];
            for (int index = 0; index < container.Children.Count; index++) {
                int row = index / safeColumns;
                int column = index % safeColumns;
                result[container.Children[index]] = new Rectangle(
                    context.PaddingX + column * width,
                    context.PaddingY + row * (30 + context.Spacing),
                    width,
                    30);
            }

            return result;
        }
    }
}
