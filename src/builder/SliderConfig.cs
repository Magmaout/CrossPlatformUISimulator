namespace CrossPlatformUISimulator.Builder {
    public sealed record SliderConfig {
        public required string Id { get; init; }
        public required string Label { get; init; }
        public double MinValue { get; init; } = 0;
        public double MaxValue { get; init; } = 100;
        public double Value { get; init; } = 50;
    }
}
