namespace CrossPlatformUISimulator.Interpreter {
    public sealed class PredicateExpression(string property, string value) : IExpression {
        public void Interpret(UIInterpreterContext context) {
            context.Selection.RemoveAll(component =>
                property.Equals("Visible", StringComparison.OrdinalIgnoreCase) && component.Visible.ToString().Equals(value, StringComparison.OrdinalIgnoreCase) == false
                || property.Equals("Enabled", StringComparison.OrdinalIgnoreCase) && component.Enabled.ToString().Equals(value, StringComparison.OrdinalIgnoreCase) == false
                || property.Equals("Id", StringComparison.OrdinalIgnoreCase) && component.Id.Equals(value, StringComparison.OrdinalIgnoreCase) == false);
        }

        public int Count => 0;

        public IExpression this[int index] => throw new IndexOutOfRangeException("PredicateExpression has no child expressions.");

        public IEnumerator<IExpression> GetEnumerator() => System.Linq.Enumerable.Empty<IExpression>().GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
