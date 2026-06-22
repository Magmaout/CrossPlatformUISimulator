using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Interpreter {
    public sealed class UIInterpreterContext(
        IContainerComponent root,
        IIteratorFactory iteratorFactory,
        CommandManager commandManager,
        FlyweightFactory flyweightFactory,
        IApplicationTelemetry telemetry) {
        public IContainerComponent Root { get; } = root;

        public IIteratorFactory IteratorFactory { get; } = iteratorFactory;

        public CommandManager CommandManager { get; } = commandManager;

        public FlyweightFactory FlyweightFactory { get; } = flyweightFactory;

        public IApplicationTelemetry Telemetry { get; } = telemetry;

        public List<IUIComponent> Selection { get; } = [];

        public UIInterpreterContext(IContainerComponent root)
            : this(root, new IteratorFactory(), new CommandManager(), new FlyweightFactory(), ApplicationTelemetrySingleton.Instance) {
        }
    }
}
