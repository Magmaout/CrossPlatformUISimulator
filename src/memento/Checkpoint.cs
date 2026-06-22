namespace CrossPlatformUISimulator.Memento {
    public sealed record Checkpoint(string Label, IMemento Snapshot, DateTime CreatedAt);
}
