using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Theme {
    public interface IThemeFactory {
        string ThemeName { get; }

        ThemeConfiguration Configuration { get; }

        IButton CreateButton();

        ICheckBox CreateCheckBox();

        IDialogRenderer CreateDialogRenderer();

        IFontEngine CreateFontEngine();

        IRenderingStrategy CreateRenderingStrategy();
    }
}
