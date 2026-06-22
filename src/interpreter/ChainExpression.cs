namespace CrossPlatformUISimulator.Interpreter {
    public sealed class ChainExpression(IReadOnlyList<IExpression> expressions) : IExpression {
        public void Interpret(UIInterpreterContext context) {
            foreach (IExpression expression in expressions) {
                expression.Interpret(context);
            }
        }

        public int Count => expressions.Count;

        public IExpression this[int index] => expressions[index];

        public IEnumerator<IExpression> GetEnumerator() => expressions.GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
