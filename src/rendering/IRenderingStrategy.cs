using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Rendering {
    public interface IRenderingStrategy {
        string Name { get; }

        void DrawBackground(Rectangle rect, Color fill, IRenderingContext context);

        void DrawBorder(Rectangle rect, Color stroke, float thickness, IRenderingContext context);

        void DrawText(string text, FontMetrics font, Point position, Color color, IRenderingContext context);

        bool HitTest(Rectangle bounds, Point cursor);

        void DisposeResources();
    }
}
