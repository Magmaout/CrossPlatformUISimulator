using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Iterator {
    public sealed class DepthFirstIterator(IUIComponent root) : IUIComponentIterator {
        private readonly IUIComponent _root = root;
        private Stack<IUIComponent> _stack = new([root]);
        private IUIComponent? _current;
        private bool _started;

        public IUIComponent Current => _current ?? throw new InvalidOperationException("Iterator is not positioned on an item.");

        object System.Collections.IEnumerator.Current => Current;

        public bool HasNext() {
            while (_stack.Count > 0) {
                IUIComponent peek = _stack.Peek();
                if (peek is ILazyComponentProxy { IsMaterialized: false }) {
                    _stack.Pop();
                    continue;
                }
                return true;
            }
            return false;
        }

        public IUIComponent Next() {
            if (!MoveNext()) {
                throw new InvalidOperationException("No more elements in iterator.");
            }
            return Current;
        }

        public bool MoveNext() {
            _started = true;
            while (_stack.Count > 0) {
                IUIComponent next = _stack.Pop();
                if (next is ILazyComponentProxy { IsMaterialized: false }) {
                    continue;
                }

                if (next is IContainerComponent container) {
                    foreach (IUIComponent child in container.Children.Reverse()) {
                        _stack.Push(child);
                    }
                }

                _current = next;
                return true;
            }

            _current = null;
            return false;
        }

        public void Reset() {
            _stack = new Stack<IUIComponent>([_root]);
            _current = null;
            _started = false;
        }

        public void Dispose() => _stack.Clear();
    }
}
