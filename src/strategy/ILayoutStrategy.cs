using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Strategy {
    public interface ILayoutStrategy {
        IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(IContainerComponent container, LayoutContext context);
    }
}
