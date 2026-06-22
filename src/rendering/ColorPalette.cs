namespace CrossPlatformUISimulator.Rendering {
    public sealed record ColorPalette {
        public required Color Background { get; init; }
        public required Color Foreground { get; init; }
        public required Color Accent { get; init; }
        public required Color Border { get; init; }
    }
}
