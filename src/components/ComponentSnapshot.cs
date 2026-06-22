using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;

namespace CrossPlatformUISimulator.Components {
    internal sealed record ComponentSnapshot : IMemento {
        public required string Id { get; init; }

        public required string Text { get; init; }

        public required bool Visible { get; init; }

        public required bool Enabled { get; init; }

        public required Rectangle BoundingBox { get; init; }

        public required StyleKey StyleKey { get; init; }

        public required string StateName { get; init; }

        public required IReadOnlyList<IMemento> Children { get; init; }
    }
}
