using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Commands {
    public sealed class CommandManager(int maxHistorySize = 1000) {
        private readonly object _gate = new();
        private readonly LinkedList<IUICommand> _history = [];
        private readonly Stack<IUICommand> _redo = [];

        public IReadOnlyList<IUICommand> History {
            get {
                lock (_gate) {
                    return _history.ToArray();
                }
            }
        }

        public void Execute(IUICommand command) {
            ArgumentNullException.ThrowIfNull(command);
            lock (_gate) {
                command.Execute();
                _history.AddLast(command);
                while (_history.Count > maxHistorySize) {
                    _history.RemoveFirst();
                }

                _redo.Clear();
                ApplicationTelemetrySingleton.Instance.LogOperation("Command", "Execute", TimeSpan.Zero, command.Description);
            }
        }

        public void Undo() {
            lock (_gate) {
                if (_history.Last?.Value is not { } command) {
                    return;
                }

                _history.RemoveLast();
                command.Undo();
                _redo.Push(command);
                ApplicationTelemetrySingleton.Instance.LogOperation("Command", "Undo", TimeSpan.Zero, command.Description);
            }
        }

        public void Redo() {
            lock (_gate) {
                if (_redo.Count == 0) {
                    return;
                }

                IUICommand command = _redo.Pop();
                command.Execute();
                _history.AddLast(command);
            }
        }

        public void ClearHistory() {
            lock (_gate) {
                _history.Clear();
                _redo.Clear();
            }
        }
    }
}
