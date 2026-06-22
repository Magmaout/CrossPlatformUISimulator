using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Flyweight {
    public interface IUIStyleFlyweight {
        Guid StyleId { get; }

        FontMetrics Font { get; }

        ColorPalette Palette { get; }

        ReadOnlyMemory<byte> IconBytes { get; }
    }
}
