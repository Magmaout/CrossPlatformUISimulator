namespace CrossPlatformUISimulator.Builder {
    public sealed record CheckBoxConfig {
        public required string Id { get; init; }
        public required string Label { get; init; }
        public bool IsChecked { get; init; } = false;
    }
}
