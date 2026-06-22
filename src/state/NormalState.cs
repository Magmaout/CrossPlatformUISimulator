using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.State {
    public sealed class NormalState : IComponentState {
        public string StateName => "Normal";

        public void Enter(IUIComponent context) {
        }

        public void Exit(IUIComponent context) {
        }

        public void HandleClick(IUIComponent context) =>
            ApplicationTelemetrySingleton.Instance.LogOperation("State", "Click", TimeSpan.Zero, context.Id);

        public void HandleRender(IUIComponent context, IRenderingContext ctx) {
        }
    }
}
