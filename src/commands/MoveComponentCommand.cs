using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Commands {
    public sealed class MoveComponentCommand(IUIComponent component, Point newPosition) : IUICommand {
        private Point _oldPosition;

        public string Description => $"Move {component.Id}";

        public void Execute() {
            _oldPosition = component.BoundingBox.Position;
            component.SetPosition(newPosition);
        }

        public void Undo() => component.SetPosition(_oldPosition);
    }
}
