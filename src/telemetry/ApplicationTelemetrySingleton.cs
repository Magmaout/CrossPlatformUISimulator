using System.Collections.Concurrent;
using CrossPlatformUISimulator.Flyweight;

namespace CrossPlatformUISimulator.Telemetry {
    public sealed class ApplicationTelemetrySingleton : IApplicationTelemetry {
        private static readonly Lazy<ApplicationTelemetrySingleton> LazyInstance = new(
            () => new ApplicationTelemetrySingleton(),
            LazyThreadSafetyMode.ExecutionAndPublication);

        private readonly ConcurrentDictionary<string, int> _counts = new();
        private GlobalUiSettings _settings = new("Fluent", new StyleKey("Fluent", "Default", "Segoe UI", 14));

        internal ApplicationTelemetrySingleton() {
        }

        public static ApplicationTelemetrySingleton Instance => LazyInstance.Value;

        public void LogOperation(string category, string action, TimeSpan duration, string? metadata = null) {
            string key = $"{category}.{action}";
            _counts.AddOrUpdate(key, 1, (_, value) => value + 1);
        }

        public IReadOnlyDictionary<string, int> GetOperationCounts() => new Dictionary<string, int>(_counts);

        public GlobalUiSettings GetCurrentSettings() => _settings with { };

        public void ResetForTesting() => _counts.Clear();
    }
}
