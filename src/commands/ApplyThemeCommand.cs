using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;

namespace CrossPlatformUISimulator.Commands {
    public sealed class ApplyThemeCommand(IUIComponent component, FlyweightFactory factory, StyleKey newStyleKey) : IUICommand {
        private IUIStyleFlyweight? _oldStyle;

        public string Description => $"Apply theme to {component.Id}";

        public void Execute() {
            _oldStyle = component.Style;
            component.SetStyle(factory.GetFlyweight(newStyleKey));
        }

        public void Undo() {
            if (_oldStyle is not null) {
                component.SetStyle(_oldStyle);
            }
        }
    }
}
