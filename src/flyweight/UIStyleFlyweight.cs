using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Flyweight {
    public sealed record UIStyleFlyweight : IUIStyleFlyweight {
        public required Guid StyleId { get; init; }

        public required FontMetrics Font { get; init; }

        public required ColorPalette Palette { get; init; }

        public required ReadOnlyMemory<byte> IconBytes { get; init; }
    }
}
