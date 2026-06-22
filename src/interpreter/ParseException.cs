namespace CrossPlatformUISimulator.Interpreter {
    public sealed class ParseException(int position, string expected, string context)
        : InvalidOperationException($"Parse error at {position}. Expected {expected}. Context: {context}") {
        public int Position { get; } = position;
    }
}
