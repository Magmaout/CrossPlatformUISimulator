using CrossPlatformUISimulator.Strategy;

namespace CrossPlatformUISimulator.Components {
    public interface IContainerComponent : IUIComponent {
        IReadOnlyList<IUIComponent> Children { get; }

        void AddChild(IUIComponent component);

        void RemoveChild(IUIComponent component);

        void SetLayoutStrategy(ILayoutStrategy strategy);

        IReadOnlyDictionary<IUIComponent, Geometry.Rectangle> CalculateLayout(LayoutContext context);
    }
}
