using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.State {
    public sealed class LoadingState : IComponentState {
        public string StateName => "Loading";

        public void Enter(IUIComponent context) =>
            ApplicationTelemetrySingleton.Instance.LogOperation("State", "EnterLoading", TimeSpan.Zero, context.Id);

        public void Exit(IUIComponent context) {
        }

        public void HandleClick(IUIComponent context) =>
            ApplicationTelemetrySingleton.Instance.LogOperation("State", "BlockedClick", TimeSpan.Zero, context.Id);

        public void HandleRender(IUIComponent context, IRenderingContext ctx) =>
            ctx.Record($"loading:{context.Id}");
    }
}
