using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Chain;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Interpreter;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Lifecycle;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Бенчмарки на основе System.Diagnostics.Stopwatch.
/// </summary>
public static class Benchmarks {
    public static void RunAll() {
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Benchmark Suite (System.Diagnostics)             ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        RunBenchmark("Observer Dispatch Latency", () => BenchmarkObserverDispatch(), iterations: 10000);
        RunBenchmark("State Transition Overhead", () => BenchmarkStateTransition(), iterations: 10000);
        RunBenchmark("Visitor Pattern Performance", () => BenchmarkVisitor(), iterations: 1000);
        RunBenchmark("Strategy Dispatch", () => BenchmarkStrategyDispatch(), iterations: 1000);
        RunBenchmark("Chain of Responsibility Latency", () => BenchmarkChainOfResponsibility(), iterations: 5000);
        RunBenchmark("Memento vs Command Memory", () => BenchmarkMementoCommand(), iterations: 1000);
        RunBenchmark("Template Method Execution", () => BenchmarkTemplateMethod(), iterations: 5000);
        RunBenchmark("Flyweight Memory Efficiency", () => BenchmarkFlyweight(), iterations: 10000);
        RunBenchmark("Iterator Traversal Speed", () => BenchmarkIterator(), iterations: 1000);
        RunBenchmark("Interpreter Parsing", () => BenchmarkInterpreter(), iterations: 500);

        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("Бенчмарки завершены.\n");
    }

    private static void RunBenchmark(string name, Action benchmark, int iterations) {
        Console.WriteLine($"[{name}]");
        Console.WriteLine($"  Итераций: {iterations}");

        // Warmup
        for (int i = 0; i < 100; i++) {
            benchmark();
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Замер
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++) {
            benchmark();
        }

        stopwatch.Stop();

        var avgMs = stopwatch.ElapsedMilliseconds / (double)iterations * 1000;
        var opsPerSec = iterations / (stopwatch.ElapsedMilliseconds / 1000.0);

        Console.WriteLine($"  Время: {stopwatch.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Среднее: {avgMs:F3}ms/оп");
        Console.WriteLine($"  Операций/сек: {opsPerSec:F0}");
        Console.WriteLine($"  Память: {GC.GetTotalMemory(false) / 1024 / 1024:F2} MB\n");
    }

    private static void BenchmarkObserverDispatch() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);
        var observer = new TelemetryObserver(ApplicationTelemetrySingleton.Instance);
        subject.Attach(observer);

        var data = new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow };
        subject.Notify(data);
    }

    private static void BenchmarkStateTransition() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        component.TransitionTo(new LoadingState());
        component.TransitionTo(new NormalState());
    }

    private static void BenchmarkVisitor() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));

        for (int i = 0; i < 10; i++) {
            var childPanel = new PanelComponent($"p{i}", $"Panel {i}", new Rectangle(i * 10, i * 10, 80, 60), flyweight, new RecordingRenderingStrategy("Test"));
            for (int j = 0; j < 9; j++) {
                childPanel.AddChild(new ButtonComponent($"b{i}_{j}", $"Btn {i}_{j}", new Rectangle(j * 10, 0, 70, 30), flyweight, new RecordingRenderingStrategy("Test")));
            }
            panel.AddChild(childPanel);
        }

        var visitor = new MetricsCollectorVisitor();
        panel.Accept(visitor);
    }

    private static void BenchmarkStrategyDispatch() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));

        for (int i = 0; i < 20; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var stackStrategy = new StackLayoutStrategy(true);
        var gridStrategy = new GridLayoutStrategy(4);
        var freeFormStrategy = new FreeFormLayoutStrategy();

        var context = new LayoutContext(10, 10, new Size(400, 300), 1.0);
        stackStrategy.CalculateBounds(panel, context);
        gridStrategy.CalculateBounds(panel, context);
        freeFormStrategy.CalculateBounds(panel, context);
    }

    private static void BenchmarkChainOfResponsibility() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("root", "Root", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));
        
        var validationHandler = new ValidationHandler();
        var routingHandler = new RoutingHandler(panel);
        var throttlingHandler = new ThrottlingHandler(TimeSpan.FromMilliseconds(10));
        var fallbackHandler = new FallbackHandler();

        validationHandler.SetNext(routingHandler);
        routingHandler.SetNext(throttlingHandler);
        throttlingHandler.SetNext(fallbackHandler);

        var validEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        validationHandler.Handle(validEvent);
    }

    private static void BenchmarkMementoCommand() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var mementoManager = new UIMementoManager(component);
        var commandManager = new CommandManager();
        var moveCommand = new MoveComponentCommand(component, new Point(10, 10));

        mementoManager.SaveCheckpoint("v1");
        commandManager.Execute(moveCommand);
        commandManager.Undo();
        mementoManager.RestoreCheckpoint("v1");
    }

    private static void BenchmarkTemplateMethod() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var lifecycle = new StandardComponentLifecycle();
        var context = new UIContext(component, ApplicationTelemetrySingleton.Instance, null);
        lifecycle.ExecuteLifecycle(context);
    }

    private static void BenchmarkFlyweight() {
        var factory = new FlyweightFactory();
        var key = new StyleKey("Fluent", "Default", "Segoe UI", 14);

        for (int i = 0; i < 100; i++) {
            factory.GetFlyweight(key);
        }
    }

    private static void BenchmarkIterator() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));

        for (int i = 0; i < 10; i++) {
            var childPanel = new PanelComponent($"p{i}", $"Panel {i}", new Rectangle(i * 10, i * 10, 80, 60), flyweight, new RecordingRenderingStrategy("Test"));
            for (int j = 0; j < 9; j++) {
                childPanel.AddChild(new ButtonComponent($"b{i}_{j}", $"Btn {i}_{j}", new Rectangle(j * 10, 0, 70, 30), flyweight, new RecordingRenderingStrategy("Test")));
            }
            panel.AddChild(childPanel);
        }

        var iterator = new DepthFirstIterator(panel);
        while (iterator.HasNext()) {
            iterator.Next();
        }
    }

    private static void BenchmarkInterpreter() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var parser = new UIParser();
        var script = "SELECT Button WHERE Text CONTAINS 'Btn'";
        var expressions = parser.Parse(script);

        var context = new UIInterpreterContext(panel);
        foreach (var expr in expressions) {
            expr.Interpret(context);
        }
    }
}
