namespace CrossPlatformUISimulator.Commands {
    public sealed class MacroCommand(IReadOnlyList<IUICommand> commands, string description) : IUICommand {
        public string Description { get; } = description;

        public void Execute() {
            List<IUICommand> executed = [];
            try {
                foreach (IUICommand command in commands) {
                    command.Execute();
                    executed.Add(command);
                }
            } catch {
                for (int index = executed.Count - 1; index >= 0; index--) {
                    executed[index].Undo();
                }

                throw;
            }
        }

        public void Undo() {
            for (int index = commands.Count - 1; index >= 0; index--) {
                commands[index].Undo();
            }
        }
    }
}
