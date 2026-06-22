namespace CrossPlatformUISimulator.Events {
    public sealed record UIEvent {
        public required Guid SenderId { get; init; }

        public required string EventType { get; init; }

        public required string TargetComponentId { get; init; }

        public object? Payload { get; init; }

        public required DateTime Timestamp { get; init; }
    }
}
