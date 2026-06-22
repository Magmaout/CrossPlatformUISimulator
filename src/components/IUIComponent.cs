using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Prototype;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public interface IUIComponent : IPrototypical<IUIComponent>, IOriginator, IDisposable {
        string Id { get; }

        string Text { get; }

        bool Visible { get; }

        bool Enabled { get; }

        Rectangle BoundingBox { get; }

        IUIStyleFlyweight Style { get; }

        string StateName { get; }

        void Render(IRenderingContext context);

        void SetPosition(Point position);

        void SetText(string text);

        void SetStyle(IUIStyleFlyweight style);

        void SwitchRenderingStrategy(IRenderingStrategy newStrategy);

        void TransitionTo(IComponentState newState);

        void HandleClick();

        T? FindById<T>(string id) where T : class, IUIComponent;

        void Accept(IUIComponentVisitor visitor);
    }
}
