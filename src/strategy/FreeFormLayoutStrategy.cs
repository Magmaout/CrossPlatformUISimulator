using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Strategy {
    public sealed class FreeFormLayoutStrategy : ILayoutStrategy {
        public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(IContainerComponent container, LayoutContext context) =>
            container.Children.ToDictionary(child => child, child => child.BoundingBox);
    }
}
