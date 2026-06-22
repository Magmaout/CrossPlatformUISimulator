using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Builder {
    public sealed class ErrorDialogDirector(IThemeFactory defaultTheme) {
        public IDialog Construct(IContainerBuilder builder) =>
            builder
                .ConfigureTheme(defaultTheme)
                .SetTitle("Error")
                .SetIcon(new IconSource("error"))
                .AddButton(new ButtonConfig { Id = "ok", Text = "OK" })
                .Build();
    }
}
