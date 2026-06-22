using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.State;

namespace CrossPlatformUISimulator.Commands {
    public sealed class TransitionStateCommand(IUIComponent component, IComponentState newState) : IUICommand {
        private string _oldState = "Normal";

        public string Description => $"State {component.Id}";

        public void Execute() {
            _oldState = component.StateName;
            component.TransitionTo(newState);
        }

        public void Undo() =>
            component.TransitionTo(_oldState == "Loading" ? new LoadingState() : _oldState == "Error" ? new ErrorState("undo") : new NormalState());
    }
}
