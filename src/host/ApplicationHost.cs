using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Host {
    public sealed class ApplicationHost(IThemeFactory themeFactory, IWidgetFactory widgetFactory) {
        public IContainerComponent BuildTestWindow() {
            if (!widgetFactory.ExpectedTheme.Equals(themeFactory.ThemeName, StringComparison.OrdinalIgnoreCase)) {
                throw new InvalidOperationException($"Widget factory for '{widgetFactory.ExpectedTheme}' is not compatible with theme '{themeFactory.ThemeName}'.");
            }

            IDialogRenderer renderer = themeFactory.CreateDialogRenderer();
            IButton button = themeFactory.CreateButton();
            ICheckBox checkBox = themeFactory.CreateCheckBox();
            IUIComponent dynamicWidget = widgetFactory.CreateWidget(new WidgetConfig {
                Type = WidgetType.TextBox,
                Id = "dynamic-textbox",
                Text = "Dynamic",
                Bounds = new Rectangle(10, 90, 160, 30),
                StyleKey = themeFactory.Configuration.DefaultStyleKey
            });
            DialogComponent dialog = new("host-dialog", "Host", new Rectangle(0, 0, 400, 260), button.Style, themeFactory.CreateRenderingStrategy());
            dialog.AddChild(button);
            dialog.AddChild(checkBox);
            dialog.AddChild(dynamicWidget);
            renderer.Show(dialog, new RecordingRenderingContext());
            return dialog;
        }
    }
}
