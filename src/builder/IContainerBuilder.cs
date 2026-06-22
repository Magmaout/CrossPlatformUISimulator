using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Builder {
    public interface IContainerBuilder {
        IContainerBuilder SetTitle(string title);

        IContainerBuilder AddButton(ButtonConfig config);

        IContainerBuilder AddCheckBox(CheckBoxConfig config);

        IContainerBuilder AddTextBox(TextBoxConfig config);

        IContainerBuilder AddSlider(SliderConfig config);

        IContainerBuilder SetIcon(IconSource source);

        IContainerBuilder ConfigureTheme(IThemeFactory theme);

        IContainerBuilder AddCustomWidget(IUIComponent widget);

        IDialog Build();
    }
}
