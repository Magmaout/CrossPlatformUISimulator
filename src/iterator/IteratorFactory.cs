using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Iterator {
    public sealed class IteratorFactory : IIteratorFactory {
        public IUIComponentIterator CreateDfs(IUIComponent root, Func<IUIComponent, bool>? predicate = null) {
            IUIComponentIterator iterator = new DepthFirstIterator(root);
            return predicate is null ? iterator : new FilteredIterator(iterator, predicate);
        }

        public IUIComponentIterator CreateBfs(IUIComponent root, Func<IUIComponent, bool>? predicate = null) {
            IUIComponentIterator iterator = new BreadthFirstIterator(root);
            return predicate is null ? iterator : new FilteredIterator(iterator, predicate);
        }

        public IUIComponentIterator CreateProxyAware(IUIComponent root) => new DepthFirstIterator(root);

        public IUIComponentIterator CreateDepthFirst(IUIComponent root) => new DepthFirstIterator(root);

        public IUIComponentIterator CreateBreadthFirst(IUIComponent root) => new BreadthFirstIterator(root);

        public IUIComponentIterator CreateFiltered(IUIComponent root, Func<IUIComponent, bool> predicate) =>
            new FilteredIterator(new DepthFirstIterator(root), predicate);
    }
}
