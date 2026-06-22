using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Builder {
    public sealed class MultiChoiceDialogDirector(IThemeFactory defaultTheme) {
        public IDialog Construct(IContainerBuilder builder) =>
            builder
                .ConfigureTheme(defaultTheme)
                .SetTitle("Choose")
                .AddButton(new ButtonConfig { Id = "one", Text = "One" })
                .AddButton(new ButtonConfig { Id = "two", Text = "Two" })
                .AddButton(new ButtonConfig { Id = "three", Text = "Three" })
                .Build();
    }
}
