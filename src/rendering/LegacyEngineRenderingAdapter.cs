using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Rendering {
    public sealed class LegacyEngineRenderingAdapter(LegacyGraphicsEngine engine) : IRenderingStrategy {
        private readonly LegacyGraphicsEngine _engine = engine;

        public string Name => "LegacyAdapter";

        public void DrawBackground(Rectangle rect, Color fill, IRenderingContext context) =>
            context.Record($"legacy-background:{rect}:{fill}");

        public void DrawBorder(Rectangle rect, Color stroke, float thickness, IRenderingContext context) {
            if (thickness <= 0) {
                throw new NotSupportedException("Legacy engine cannot draw invisible borders.");
            }

            _engine.DrawNativeButton(rect.X, rect.Y, rect.Width, rect.Height, $"border:{stroke.R},{stroke.G},{stroke.B}");
            context.Record($"legacy-border:{rect}");
        }

        public void DrawText(string text, FontMetrics font, Point position, Color color, IRenderingContext context) {
            _engine.RenderTextRaster(font.Family, font.Size, color.R, color.G, color.B, position.X, position.Y, text);
            context.Record($"legacy-text:{text}");
        }

        public bool HitTest(Rectangle bounds, Point cursor) => bounds.Contains(cursor);

        public void DisposeResources() {
        }
    }
}
