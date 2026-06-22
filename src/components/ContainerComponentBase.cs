using System.Collections.ObjectModel;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Strategy;

namespace CrossPlatformUISimulator.Components {
    public abstract class ContainerComponentBase(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : UIComponentBase(id, text, boundingBox, style, renderingStrategy), IContainerComponent {
        private readonly List<IUIComponent> _children = [];
        private readonly object _gate = new();
        private ILayoutStrategy _layoutStrategy = new FreeFormLayoutStrategy();

        public IReadOnlyList<IUIComponent> Children {
            get {
                lock (_gate) {
                    return new ReadOnlyCollection<IUIComponent>([.. _children]);
                }
            }
        }

        public void AddChild(IUIComponent component) {
            ArgumentNullException.ThrowIfNull(component);
            lock (_gate) {
                if (component.FindById<IUIComponent>(Id) is not null) {
                    throw new InvalidOperationException("Cannot add a component that already contains this container.");
                }

                if (FindById<IUIComponent>(component.Id) is not null) {
                    throw new InvalidOperationException($"Duplicate component id '{component.Id}' in subtree.");
                }

                _children.Add(component);
            }
        }

        public void RemoveChild(IUIComponent component) {
            lock (_gate) {
                _children.Remove(component);
            }
        }

        public override void Render(IRenderingContext context) {
            base.Render(context);
            foreach (IUIComponent child in Children) {
                child.Render(context);
            }
        }

        public override T? FindById<T>(string id) where T : class {
            if (base.FindById<T>(id) is { } self) {
                return self;
            }

            Stack<IUIComponent> stack = new(Children.Reverse());
            while (stack.Count > 0) {
                IUIComponent current = stack.Pop();
                if (current.Id == id && current is T matched) {
                    return matched;
                }

                if (current is IContainerComponent container) {
                    foreach (IUIComponent child in container.Children.Reverse()) {
                        stack.Push(child);
                    }
                }
            }

            return null;
        }

        public void SetLayoutStrategy(ILayoutStrategy strategy) {
            ArgumentNullException.ThrowIfNull(strategy);
            Interlocked.Exchange(ref _layoutStrategy, strategy);
            Publish("LayoutStrategy", string.Empty, strategy.GetType().Name);
        }

        public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateLayout(LayoutContext context) =>
            _layoutStrategy.CalculateBounds(this, context);

        public override IMemento CreateMemento() {
            ComponentSnapshot own = (ComponentSnapshot)base.CreateMemento();
            return own with { Children = Children.Select(child => child.CreateMemento()).ToArray() };
        }

        public override void Restore(IMemento memento) {
            if (memento is not ComponentSnapshot snapshot || snapshot.Children.Count != Children.Count) {
                throw new MementoIncompatibleException($"Snapshot structure is incompatible with container {Id}.");
            }

            base.Restore(memento);
            for (int index = 0; index < Children.Count; index++) {
                Children[index].Restore(snapshot.Children[index]);
            }
        }

        protected void CopyChildrenTo(ContainerComponentBase clone) {
            foreach (IUIComponent child in Children) {
                clone.AddChild(child.Clone());
            }
        }
    }
}
