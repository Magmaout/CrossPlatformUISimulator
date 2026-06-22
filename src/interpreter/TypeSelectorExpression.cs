using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Interpreter {
    public sealed class TypeSelectorExpression(string selector) : IExpression {
        public void Interpret(UIInterpreterContext context) {
            context.Selection.Clear();
            using Iterator.IUIComponentIterator iterator = context.IteratorFactory.CreateDfs(context.Root);
            while (iterator.MoveNext()) {
                IUIComponent component = iterator.Current;
                if (selector == "*" || component.GetType().Name.StartsWith(selector, StringComparison.OrdinalIgnoreCase)) {
                    context.Selection.Add(component);
                }
            }
        }

        public int Count => 0;

        public IExpression this[int index] => throw new IndexOutOfRangeException("TypeSelectorExpression has no child expressions.");

        public IEnumerator<IExpression> GetEnumerator() => System.Linq.Enumerable.Empty<IExpression>().GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
