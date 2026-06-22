using System.Collections.ObjectModel;

namespace CrossPlatformUISimulator.Rendering {
    public sealed class RecordingRenderingContext : IRenderingContext {
        private readonly List<string> _operations = [];

        public IReadOnlyList<string> Operations => new ReadOnlyCollection<string>(_operations);

        public void Record(string operation) => _operations.Add(operation);
    }
}
