using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Decorators {
    public abstract class DecoratorComponent(IUIComponent inner) : IUIComponent {
        protected IUIComponent Inner { get; } = inner;

        public string Id => Inner.Id;

        public string Text => Inner.Text;

        public bool Visible => Inner.Visible;

        public bool Enabled => Inner.Enabled;

        public Rectangle BoundingBox => Inner.BoundingBox;

        public IUIStyleFlyweight Style => Inner.Style;

        public string StateName => Inner.StateName;

        public virtual void Render(IRenderingContext context) => Inner.Render(context);

        public void SetPosition(Point position) => Inner.SetPosition(position);

        public void SetText(string text) => Inner.SetText(text);

        public void SetStyle(IUIStyleFlyweight style) => Inner.SetStyle(style);

        public void SwitchRenderingStrategy(IRenderingStrategy newStrategy) => Inner.SwitchRenderingStrategy(newStrategy);

        public void TransitionTo(IComponentState newState) => Inner.TransitionTo(newState);

        public void HandleClick() => Inner.HandleClick();

        public T? FindById<T>(string id) where T : class, IUIComponent => Inner.FindById<T>(id);

        public virtual IUIComponent Clone() => Inner.Clone();

        public IMemento CreateMemento() => Inner.CreateMemento();

        public void Restore(IMemento memento) => Inner.Restore(memento);

        public virtual void Accept(IUIComponentVisitor visitor) {
            visitor.Visit(this);
            Inner.Accept(visitor);
        }

        public void Dispose() => Inner.Dispose();
    }
}
