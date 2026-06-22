using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Factories {
    public sealed record WidgetConfig {
        public required WidgetType Type { get; init; }

        public required string Id { get; init; }

        public required string Text { get; init; }

        public required Rectangle Bounds { get; init; }

        public required StyleKey StyleKey { get; init; }
    }
}
