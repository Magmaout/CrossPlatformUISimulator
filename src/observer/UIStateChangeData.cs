namespace CrossPlatformUISimulator.Observer {
    public sealed record UIStateChangeData {
        public required string StateType { get; init; }

        public required string OldValue { get; init; }

        public required string NewValue { get; init; }

        public required DateTime Timestamp { get; init; }
    }
}
