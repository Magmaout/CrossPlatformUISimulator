using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.State {
    public sealed class ErrorState(string message) : IComponentState {
        public string StateName => "Error";

        public string Message { get; } = message;

        public void Enter(IUIComponent context) =>
            ApplicationTelemetrySingleton.Instance.LogOperation("State", "EnterError", TimeSpan.Zero, Message);

        public void Exit(IUIComponent context) {
        }

        public void HandleClick(IUIComponent context) =>
            ApplicationTelemetrySingleton.Instance.LogOperation("State", "ErrorClick", TimeSpan.Zero, context.Id);

        public void HandleRender(IUIComponent context, IRenderingContext ctx) =>
            ctx.Record($"error:{context.Id}:{Message}");
    }
}
