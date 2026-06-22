using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Observer {
    public sealed class TelemetryObserver(IApplicationTelemetry telemetry) : IUIStateObserver {
        public void OnStateChange(IUIComponent component, UIStateChangeData data) =>
            telemetry.LogOperation("Observer", data.StateType, TimeSpan.Zero, $"{component.Id}:{data.NewValue}");

        public void OnError(IUIComponent component, Exception error) =>
            telemetry.LogOperation("Observer", "Error", TimeSpan.Zero, error.Message);

        public void Dispose() {
        }
    }
}
