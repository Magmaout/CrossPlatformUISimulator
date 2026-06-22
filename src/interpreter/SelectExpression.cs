namespace CrossPlatformUISimulator.Interpreter {
    public sealed class SelectExpression : IExpression {
        private readonly IExpression _selector;
        private readonly IExpression? _predicate;
        private readonly string? _orderBy;
        private readonly bool _descending;

        public SelectExpression(IExpression selector, IExpression? predicate) 
            : this(selector, predicate, null, false) {
        }

        public SelectExpression(IExpression selector, IExpression? predicate, string? orderBy, bool descending) {
            _selector = selector;
            _predicate = predicate;
            _orderBy = orderBy;
            _descending = descending;
        }

        public void Interpret(UIInterpreterContext context) {
            _selector.Interpret(context);
            _predicate?.Interpret(context);
            context.Telemetry.LogOperation("Interpreter", "Select", TimeSpan.Zero, context.Selection.Count.ToString());
        }

        public int Count => _predicate is null ? 1 : 2;

        public IExpression this[int index] => index switch {
            0 => _selector,
            1 when _predicate is not null => _predicate,
            _ => throw new IndexOutOfRangeException()
        };

        public IEnumerator<IExpression> GetEnumerator() {
            yield return _selector;
            if (_predicate is not null) {
                yield return _predicate;
            }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
