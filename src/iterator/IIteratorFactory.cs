using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Iterator {
    public interface IIteratorFactory {
        IUIComponentIterator CreateDfs(IUIComponent root, Func<IUIComponent, bool>? predicate = null);

        IUIComponentIterator CreateBfs(IUIComponent root, Func<IUIComponent, bool>? predicate = null);

        IUIComponentIterator CreateProxyAware(IUIComponent root);

        IUIComponentIterator CreateDepthFirst(IUIComponent root);

        IUIComponentIterator CreateBreadthFirst(IUIComponent root);

        IUIComponentIterator CreateFiltered(IUIComponent root, Func<IUIComponent, bool> predicate);
    }
}
