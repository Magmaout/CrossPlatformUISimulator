using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Memento {
    public sealed class UIMementoManager(IOriginator originator, int maxCheckpoints = 20) {
        private readonly object _gate = new();
        private readonly LinkedList<Checkpoint> _history = [];

        public IReadOnlyList<Checkpoint> History {
            get {
                lock (_gate) {
                    return _history.ToArray();
                }
            }
        }

        public void SaveCheckpoint(string label) {
            ArgumentException.ThrowIfNullOrWhiteSpace(label);
            lock (_gate) {
                _history.AddLast(new Checkpoint(label, originator.CreateMemento(), DateTime.UtcNow));
                while (_history.Count > maxCheckpoints) {
                    _history.RemoveFirst();
                }

                ApplicationTelemetrySingleton.Instance.LogOperation("Memento", "Save", TimeSpan.Zero, label);
            }
        }

        public void RestoreCheckpoint(string label) {
            lock (_gate) {
                Checkpoint checkpoint = _history.LastOrDefault(item => item.Label == label)
                    ?? throw new InvalidOperationException($"Checkpoint '{label}' was not found.");
                originator.Restore(checkpoint.Snapshot);
                ApplicationTelemetrySingleton.Instance.LogOperation("Memento", "Restore", TimeSpan.Zero, label);
            }
        }

        public void ClearHistory() {
            lock (_gate) {
                _history.Clear();
            }
        }
    }
}
