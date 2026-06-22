namespace CrossPlatformUISimulator.Interpreter {
    public interface IExpression : IEnumerable<IExpression> {
        void Interpret(UIInterpreterContext context);
        int Count { get; }
        IExpression this[int index] { get; }
    }
}
