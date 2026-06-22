using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Iterator {
    public sealed class BreadthFirstIterator(IUIComponent root) : IUIComponentIterator {
        private readonly IUIComponent _root = root;
        private Queue<IUIComponent> _queue = new([root]);
        private IUIComponent? _current;

        public IUIComponent Current => _current ?? throw new InvalidOperationException("Iterator is not positioned on an item.");

        object System.Collections.IEnumerator.Current => Current;

        public bool HasNext() => _queue.Count > 0;

        public IUIComponent Next() {
            if (!MoveNext()) {
                throw new InvalidOperationException("No more elements in iterator.");
            }
            return Current;
        }

        public bool MoveNext() {
            while (_queue.Count > 0) {
                IUIComponent next = _queue.Dequeue();
                if (next is ILazyComponentProxy { IsMaterialized: false }) {
                    continue;
                }

                if (next is IContainerComponent container) {
                    foreach (IUIComponent child in container.Children) {
                        _queue.Enqueue(child);
                    }
                }

                _current = next;
                return true;
            }

            _current = null;
            return false;
        }

        public void Reset() {
            throw new NotSupportedException("BFS iterator reset is intentionally not supported.");
        }

        public void Dispose() => _queue.Clear();
    }
}
