namespace CrossPlatformUISimulator.Commands {
    public interface IUICommand {
        string Description { get; }

        void Execute();

        void Undo();
    }
}
