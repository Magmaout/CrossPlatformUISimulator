namespace CrossPlatformUISimulator.Builder {
    public sealed record TextBoxConfig {
        public required string Id { get; init; }
        public required string Placeholder { get; init; }
        public string? Text { get; init; } = null;
        public bool IsReadOnly { get; init; } = false;
    }
}
