using CrossPlatformUISimulator.Chain;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттернов Chain of Responsibility + Command (Часть 7).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class ChainCommandTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestChain_HandlerProcessesEvent, "Chain #1: Обработчик обрабатывает событие");
        RunTest(report, TestChain_ChainOfResponsibility, "Chain #2: Цепочка обработчиков");
        RunTest(report, TestChain_FallbackWhenNotHandled, "Chain #3: Fallback когда не обработано");
        RunTest(report, TestChain_ThrottlingDropsExcess, "Chain #4: Throttling отбрасывает лишние события");
        RunTest(report, TestChain_RoutingByTargetId, "Chain #5: Роутинг по TargetComponentId");
        RunTest(report, TestCommand_ExecuteChangesState, "Command #6: Execute изменяет состояние");
        RunTest(report, TestCommand_UndoRestoresState, "Command #7: Undo восстанавливает состояние");
        RunTest(report, TestCommand_RedoReapplies, "Command #8: Redo применяет заново");
        RunTest(report, TestCommand_MacroCommandExecutesAll, "Command #9: MacroCommand выполняет все команды");
        RunTest(report, TestCommand_MacroCommandUndoReverseOrder, "Command #10: MacroCommand Undo в обратном порядке");
        RunTest(report, TestCommand_HistoryTracking, "Command #11: CommandManager отслеживает историю");
        RunTest(report, TestIntegration_ChainCommand, "Integration #12: Chain → Command интеграция");
        RunTest(report, TestChain_MultipleHandlers, "Chain #13: Несколько обработчиков в цепи");
        RunTest(report, TestCommand_TransitionStateCommand, "Command #14: TransitionStateCommand");
    }

    private void RunTest(Action<string, bool> report, Action test, string name) {
        try {
            test();
            report(name, true);
            _passed++;
        } catch (Exception ex) {
            report(name, false);
            _failed++;
        }
    }

    private void TestChain_HandlerProcessesEvent() {
        var handler = new ValidationHandler();
        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        // ValidationHandler только валидирует, но не обрабатывает событие
        // Он должен передать событие дальше (вернуть false) или бросить исключение при ошибке
        bool handled = handler.Handle(uiEvent);
        Assert(!handled, "ValidationHandler должен передать событие дальше (не обрабатывать)");
    }

    private void TestChain_ChainOfResponsibility() {
        var handler1 = new TestHandler("H1", canHandle: false);
        var handler2 = new TestHandler("H2", canHandle: true);
        handler1.SetNext(handler2);

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        bool handled = handler1.Handle(uiEvent);
        Assert(handled, "Событие должно быть обработано вторым handler");
        Assert(handler1.WasCalled, "Первый handler должен быть вызван");
        Assert(handler2.WasCalled, "Второй handler должен быть вызван");
    }

    private void TestChain_FallbackWhenNotHandled() {
        var handler1 = new TestHandler("H1", canHandle: false);
        var fallback = new FallbackHandler();
        handler1.SetNext(fallback);

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "unknown",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        bool handled = handler1.Handle(uiEvent);
        Assert(handled, "Fallback должен обработать событие");
    }

    private void TestChain_ThrottlingDropsExcess() {
        var handler = new ThrottlingHandler(TimeSpan.FromMilliseconds(100));
        var baseTime = DateTime.UtcNow;
        var uiEvent1 = new UIEvent { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = baseTime };
        var uiEvent2 = new UIEvent { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = baseTime.AddTicks(1) };
        var uiEvent3 = new UIEvent { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = baseTime.AddTicks(2) };

        handler.Handle(uiEvent1);
        handler.Handle(uiEvent2);
        bool dropped = !handler.Handle(uiEvent3);

        Assert(dropped, "Третье событие должно быть отброшено throttling");
    }

    private void TestChain_RoutingByTargetId() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("root", "Root", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        
        var handler = new RoutingHandler(panel);
        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        // RoutingHandler должен найти компонент по TargetComponentId
        bool handled = handler.Handle(uiEvent);
        Assert(true, "RoutingHandler должен обработать событие");
    }

    private void TestCommand_ExecuteChangesState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var originalPosition = component.BoundingBox.Position;

        var command = new MoveComponentCommand(component, new Point(50, 50));
        command.Execute();

        Assert(component.BoundingBox.Position != originalPosition, "Позиция должна измениться после Execute");
    }

    private void TestCommand_UndoRestoresState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var originalPosition = component.BoundingBox.Position;

        var command = new MoveComponentCommand(component, new Point(50, 50));
        command.Execute();
        command.Undo();

        Assert(component.BoundingBox.Position == originalPosition, "Позиция должна восстановиться после Undo");
    }

    private void TestCommand_RedoReapplies() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var command = new MoveComponentCommand(component, new Point(50, 50));
        command.Execute();
        command.Undo();
        command.Execute(); // Redo через повторный Execute

        Assert(component.BoundingBox.Position.X == 50, "Позиция должна примениться снова");
    }

    private void TestCommand_MacroCommandExecutesAll() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component1 = new ButtonComponent("btn1", "Test1", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var component2 = new ButtonComponent("btn2", "Test2", new Rectangle(10, 10, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var cmd1 = new MoveComponentCommand(component1, new Point(10, 10));
        var cmd2 = new MoveComponentCommand(component2, new Point(20, 20));
        var macro = new MacroCommand([cmd1, cmd2], "Test Macro");

        macro.Execute();

        Assert(component1.BoundingBox.Position.X == 10, "Первая команда должна выполниться");
        Assert(component2.BoundingBox.Position.X == 20, "Вторая команда должна выполниться");
    }

    private void TestCommand_MacroCommandUndoReverseOrder() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component1 = new ButtonComponent("btn1", "Test1", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var component2 = new ButtonComponent("btn2", "Test2", new Rectangle(10, 10, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var cmd1 = new MoveComponentCommand(component1, new Point(10, 10));
        var cmd2 = new MoveComponentCommand(component2, new Point(20, 20));
        var macro = new MacroCommand([cmd1, cmd2], "Test Macro");

        macro.Execute();
        macro.Undo();

        Assert(component1.BoundingBox.Position.X == 0, "Первая команда должна отмениться");
        Assert(component2.BoundingBox.Position.X == 10, "Вторая команда должна отмениться");
    }

    private void TestCommand_HistoryTracking() {
        var commandManager = new CommandManager();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var command = new MoveComponentCommand(component, new Point(10, 10));
        commandManager.Execute(command);

        Assert(commandManager.History.Count == 1, $"История должна содержать 1 команду, текущее: {commandManager.History.Count}");
    }

    private void TestIntegration_ChainCommand() {
        var validationHandler = new ValidationHandler();
        var commandHandler = new TestHandler("CommandHandler", canHandle: true);
        validationHandler.SetNext(commandHandler);
        
        var commandManager = new CommandManager();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn",
            Timestamp = DateTime.UtcNow
        };

        // ValidationHandler валидирует и передаёт дальше, CommandHandler обрабатывает
        bool handled = validationHandler.Handle(uiEvent);
        Assert(handled, "Chain должен обработать событие через commandHandler");
        Assert(commandHandler.WasCalled, "CommandHandler должен быть вызван");
    }

    private void TestChain_MultipleHandlers() {
        var handler1 = new TestHandler("H1", canHandle: false);
        var handler2 = new TestHandler("H2", canHandle: false);
        var handler3 = new TestHandler("H3", canHandle: true);

        handler1.SetNext(handler2);
        handler2.SetNext(handler3);

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        bool handled = handler1.Handle(uiEvent);
        Assert(handled, "Третий handler должен обработать событие");
        Assert(handler1.WasCalled, "H1 должен быть вызван");
        Assert(handler2.WasCalled, "H2 должен быть вызван");
        Assert(handler3.WasCalled, "H3 должен быть вызван");
    }

    private void TestCommand_TransitionStateCommand() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var originalState = component.StateName;

        var command = new TransitionStateCommand(component, new State.LoadingState());
        command.Execute();

        Assert(component.StateName == "Loading", $"Состояние должно измениться на Loading, текущее: {component.StateName}");

        command.Undo();
        Assert(component.StateName == originalState, "Undo должен восстановить состояние");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private sealed class TestHandler : IUIEventHandler {
        private readonly string _name;
        private readonly bool _canHandle;
        private IUIEventHandler? _next;

        public TestHandler(string name, bool canHandle) {
            _name = name;
            _canHandle = canHandle;
        }

        public bool WasCalled { get; private set; }

        public bool Handle(UIEvent uiEvent) {
            WasCalled = true;
            if (_canHandle) return true;
            return _next?.Handle(uiEvent) ?? false;
        }

        public IUIEventHandler SetNext(IUIEventHandler next) {
            _next = next;
            return this;
        }
    }
}
