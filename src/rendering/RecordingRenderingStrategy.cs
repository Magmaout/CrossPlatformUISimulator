using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Rendering {
    public sealed class RecordingRenderingStrategy(string name) : IRenderingStrategy {
        public string Name { get; } = name;

        public void DrawBackground(Rectangle rect, Color fill, IRenderingContext context) =>
            context.Record($"{Name}:background:{rect}");

        public void DrawBorder(Rectangle rect, Color stroke, float thickness, IRenderingContext context) =>
            context.Record($"{Name}:border:{thickness}:{rect}");

        public void DrawText(string text, FontMetrics font, Point position, Color color, IRenderingContext context) =>
            context.Record($"{Name}:text:{text}@{position}");

        public bool HitTest(Rectangle bounds, Point cursor) => bounds.Contains(cursor);

        public void DisposeResources() {
        }
    }
}
