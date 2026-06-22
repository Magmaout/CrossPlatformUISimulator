using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Theme {
    public interface IFontEngine {
        FontMetrics DefaultFont { get; }

        int MeasureWidth(string text);
    }
}
