using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Rendering {
    public sealed class LegacyGraphicsEngine {
        private readonly List<string> _calls = [];

        public IReadOnlyList<string> Calls => _calls;

        public void InitializeRawContext(IntPtr windowHandle) => _calls.Add($"init:{windowHandle}");

        public void DrawNativeButton(int x, int y, int width, int height, string legacyLabel) =>
            _calls.Add($"button:{x}:{y}:{width}:{height}:{legacyLabel}");

        public void RenderTextRaster(string fontName, int size, int r, int g, int b, int x, int y, string text) =>
            _calls.Add($"text:{fontName}:{size}:{r}:{g}:{b}:{x}:{y}:{text}");

        public void ShowModalWindow(IntPtr parent, string title, bool blockInput) =>
            _calls.Add($"modal:{parent}:{title}:{blockInput}");
    }
}
