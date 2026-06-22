using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Iterator {
    public sealed class FilteredIterator(IUIComponentIterator inner, Func<IUIComponent, bool> predicate) : IUIComponentIterator {
        private IUIComponent? _next;
        private bool _hasNext;
        private bool _initialized;

        public IUIComponent Current => inner.Current;

        object System.Collections.IEnumerator.Current => Current;

        private void EnsureNext() {
            if (_initialized) return;
            _initialized = true;
            _hasNext = false;
            while (inner.MoveNext()) {
                if (predicate(inner.Current)) {
                    _next = inner.Current;
                    _hasNext = true;
                    break;
                }
            }
        }

        public bool HasNext() {
            EnsureNext();
            return _hasNext;
        }

        public IUIComponent Next() {
            EnsureNext();
            if (!_hasNext) {
                throw new InvalidOperationException("No more elements in filtered iterator.");
            }
            _initialized = false;
            _hasNext = false;
            return _next!;
        }

        public bool MoveNext() {
            if (HasNext()) {
                _initialized = false;
                return true;
            }
            return false;
        }

        public void Reset() => inner.Reset();

        public void Dispose() => inner.Dispose();
    }
}
