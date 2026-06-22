using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Strategy {
    public sealed class LayoutContext {
        public int PaddingX { get; init; } = 10;
        public int PaddingY { get; init; } = 10;
        public int Spacing { get; init; } = 8;
        public Size AvailableSize { get; init; } = new(400, 300);

        public int Padding => PaddingX;

        public LayoutContext() {
        }

        public LayoutContext(int paddingX, int paddingY, Size availableSize, double scale = 1.0) {
            PaddingX = paddingX;
            PaddingY = paddingY;
            AvailableSize = new((int)(availableSize.Width * scale), (int)(availableSize.Height * scale));
        }
    }
}