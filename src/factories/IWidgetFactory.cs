using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Factories {
    public interface IWidgetFactory {
        string ExpectedTheme { get; }

        IUIComponent CreateWidget(WidgetConfig config);
    }
}
