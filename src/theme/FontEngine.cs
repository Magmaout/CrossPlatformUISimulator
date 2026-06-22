using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Theme {
    public sealed class FontEngine(FontMetrics defaultFont) : IFontEngine {
        public FontMetrics DefaultFont { get; } = defaultFont;

        public int MeasureWidth(string text) => text.Length * DefaultFont.Size / 2;
    }
}
